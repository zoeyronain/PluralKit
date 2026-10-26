using System;
using System.Threading.Tasks;

using App.Metrics;

using Autofac;

using NodaTime;

using Humanizer;

using Myriad.Builders;
using Myriad.Cache;
using Myriad.Extensions;
using Myriad.Gateway;
using Myriad.Rest;
using Myriad.Rest.Exceptions;
using Myriad.Rest.Types;
using Myriad.Rest.Types.Requests;
using Myriad.Types;

using PluralKit.Core;

namespace PluralKit.Bot;

public class Context
{
    private readonly ILifetimeScope _provider;

    private readonly IMetrics _metrics;
    private readonly CommandMessageService _commandMessageService;
    private readonly PrivateChannelService _dmCache;
    private readonly BotConfig _botConfig;

    private Command? _currentCommand;
    private ulong? _dmChannelId;
    private bool _hasSentDmNotice;

    public Context(ILifetimeScope provider, int shardId, Guild? guild, Channel channel, MessageCreateEvent message,
                                                    int commandParseOffset, PKSystem senderSystem, SystemConfig config,
                                                    GuildConfig? guildConfig, string[] prefixes)
    {
        Message = (Message)message;
        ShardId = shardId;
        Guild = guild;
        GuildConfig = guildConfig;
        Channel = channel;
        System = senderSystem;
        Config = config;
        Cache = provider.Resolve<IDiscordCache>();
        Database = provider.Resolve<IDatabase>();
        Repository = provider.Resolve<ModelRepository>();
        Redis = provider.Resolve<RedisService>();
        _metrics = provider.Resolve<IMetrics>();
        _provider = provider;
        _commandMessageService = provider.Resolve<CommandMessageService>();
        _dmCache = provider.Resolve<PrivateChannelService>();
        _botConfig = provider.Resolve<BotConfig>();
        CommandPrefix = message.Content?.Substring(0, commandParseOffset);
        DefaultPrefix = prefixes[0];
        Parameters = new Parameters(message.Content?.Substring(commandParseOffset));
        Rest = provider.Resolve<DiscordApiClient>();
        Cluster = provider.Resolve<Cluster>();
    }

    public readonly IDiscordCache Cache;
    public readonly DiscordApiClient Rest;

    public readonly Channel Channel;
    public User Author => Message.Author;
    public GuildMemberPartial Member => ((MessageCreateEvent)Message).Member;

    public readonly Message Message;
    public readonly Guild Guild;
    public readonly GuildConfig? GuildConfig;
    public readonly int ShardId;
    public readonly Cluster Cluster;

    public Task<PermissionSet> BotPermissions => Cache.BotPermissionsIn(Guild?.Id ?? 0, Channel.Id);
    public Task<PermissionSet> UserPermissions => Cache.PermissionsForMCE((MessageCreateEvent)Message);


    public readonly PKSystem System;
    public readonly SystemConfig Config;
    public DateTimeZone Zone => Config?.Zone ?? DateTimeZone.Utc;

    public readonly string CommandPrefix;
    public readonly string DefaultPrefix;
    public readonly Parameters Parameters;

    internal readonly IDatabase Database;
    internal readonly ModelRepository Repository;
    internal readonly RedisService Redis;

    private async Task<ulong> GetDmChannel()
    {
        if (_dmChannelId == null)
            _dmChannelId = await _dmCache.GetOrCreateDmChannel(Author.Id);
        return _dmChannelId.Value;
    }

    public Task<Message> Reply(string text = null, Embed embed = null, AllowedMentions? mentions = null, MultipartFile[]? files = null)
    {
        return Reply(new MessageRequest
        {
            Content = text,
            Embeds = embed != null ? new[] { embed } : null,
            AllowedMentions = mentions ?? new AllowedMentions()
        }, files: files);
    }

    public Task<Message> Reply(MessageComponent[] components = null, AllowedMentions? mentions = null, MultipartFile[]? files = null)
    {
        return Reply(new MessageRequest
        {
            Components = components,
            Flags = Message.MessageFlags.IsComponentsV2,
            AllowedMentions = mentions ?? new AllowedMentions()
        }, files: files);
    }

    private static Embed? ConvertComponentsToFallback(MessageComponent[] components)
    {
        var eb = new EmbedBuilder();
        var textParts = new List<string>();

        void ProcessComponent(MessageComponent comp)
        {
            if (comp.AccentColor != null && eb.Build().Color == null)
            {
                eb.Color(comp.AccentColor.Value);
            }

            if (!string.IsNullOrWhiteSpace(comp.Content))
            {
                textParts.Add(comp.Content);
            }

            if (comp.Type == ComponentType.Thumbnail && !string.IsNullOrWhiteSpace(comp.Media?.Url))
            {
                eb.Thumbnail(new Embed.EmbedThumbnail(comp.Media.Url));
            }

            if (comp.Type == ComponentType.MediaGallery && comp.Items != null)
            {
                foreach (var item in comp.Items)
                {
                    if (!string.IsNullOrWhiteSpace(item.Media?.Url))
                    {
                        eb.Image(new Embed.EmbedImage(item.Media.Url));
                        break;
                    }
                }
            }

            if (comp.Accessory != null)
            {
                ProcessComponent(comp.Accessory);
            }

            if (comp.Type == ComponentType.Button && !string.IsNullOrWhiteSpace(comp.Url) && !string.IsNullOrWhiteSpace(comp.Label))
            {
                textParts.Add($"[{comp.Label}]({comp.Url})");
            }

            if (comp.Components != null)
            {
                foreach (var child in comp.Components)
                {
                    ProcessComponent(child);
                }
            }
        }

        foreach (var comp in components)
        {
            ProcessComponent(comp);
        }

        var fullText = string.Join("\n\n", textParts.Where(t => !string.IsNullOrWhiteSpace(t)));
        var embed = eb.Build();
        if (!string.IsNullOrWhiteSpace(fullText))
        {
            embed = embed with { Description = fullText.Truncate(4096) };
        }

        if (!string.IsNullOrWhiteSpace(embed.Description) || embed.Thumbnail != null || embed.Image != null || (embed.Fields != null && embed.Fields.Length > 0))
        {
            return embed;
        }

        return null;
    }

    public async Task<Message> Reply(MessageRequest request, MultipartFile[]? files = null)
    {
        request.AllowedMentions ??= new AllowedMentions();

        if (request.Components != null && request.Components.Length > 0)
        {
            if (_botConfig.IsFluxer || (string.IsNullOrWhiteSpace(request.Content) && (request.Embeds == null || request.Embeds.Length == 0) && (files == null || files.Length == 0)))
            {
                var fallbackEmbed = ConvertComponentsToFallback(request.Components);
                if (fallbackEmbed != null)
                {
                    request.Embeds = request.Embeds != null && request.Embeds.Length > 0
                        ? request.Embeds.Append(fallbackEmbed).ToArray()
                        : new[] { fallbackEmbed };
                }

                if (_botConfig.IsFluxer)
                {
                    request.Components = null;
                    request.Flags &= ~Message.MessageFlags.IsComponentsV2;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(request.Content) && (request.Embeds == null || request.Embeds.Length == 0) && (files == null || files.Length == 0))
        {
            request.Content = "\u200b";
        }

        if (Guild != null)
        {
            Message msg;
            try
            {
                var dmChannelId = await GetDmChannel();
                msg = await Rest.CreateMessage(dmChannelId, request, files: files);
            }
            catch (ForbiddenException)
            {
                var errorMsg = await Rest.CreateMessage(Channel.Id, new MessageRequest
                {
                    Content = $"{Emojis.Error} Could not send reply to your direct messages. Are your direct messages closed?",
                    AllowedMentions = new AllowedMentions()
                });
                _ = DeleteAfterDelay(Rest, Channel.Id, errorMsg.Id, TimeSpan.FromSeconds(30));
                return errorMsg;
            }

            if (!_hasSentDmNotice)
            {
                _hasSentDmNotice = true;
                try
                {
                    var botPerms = await BotPermissions;
                    if (botPerms.HasFlag(PermissionSet.SendMessages))
                    {
                        var noticeMsg = await Rest.CreateMessage(Channel.Id, new MessageRequest
                        {
                            Content = "Please only interact with the bot via DM.",
                            AllowedMentions = new AllowedMentions()
                        });

                        await Repository.AddCommandMessage(new Core.CommandMessage
                        {
                            Mid = noticeMsg.Id,
                            Guild = Guild.Id,
                            Channel = Channel.Id,
                            Sender = Author.Id,
                            OriginalMid = Message.Id,
                        });

                        _ = DeleteAfterDelay(Rest, Channel.Id, noticeMsg.Id, TimeSpan.FromSeconds(30));
                    }
                }
                catch
                {
                    // Ignore channel notice failures
                }
            }

            return msg;
        }

        return await Rest.CreateMessage(Channel.Id, request, files: files);
    }

    private static async Task DeleteAfterDelay(DiscordApiClient rest, ulong channelId, ulong messageId, TimeSpan delay)
    {
        try
        {
            await Task.Delay(delay);
            await rest.DeleteMessage(channelId, messageId);
        }
        catch
        {
            // Ignore deletion errors
        }
    }

    public async Task Execute<T>(Command? commandDef, Func<T, Task> handler, bool deprecated = false)
    {
        _currentCommand = commandDef;

        if (deprecated && commandDef != null)
        {
            await Reply($"{Emojis.Warn} Server configuration has moved to `{DefaultPrefix}serverconfig`. The command you are trying to run is now `{DefaultPrefix}{commandDef.Key}`.");
        }

        try
        {
            using (_metrics.Measure.Timer.Time(BotMetrics.CommandTime, new MetricTags("Command", commandDef?.Key ?? "null")))
                await handler(_provider.Resolve<T>());

            _metrics.Measure.Meter.Mark(BotMetrics.CommandsRun);
        }
        catch (PKSyntaxError e)
        {
            await Reply($"{Emojis.Error} {e.Message}\n**Command usage:**\n> {DefaultPrefix}{commandDef?.Usage}");
        }
        catch (PKError e)
        {
            await Reply($"{Emojis.Error} {e.Message}");
        }
        catch (TimeoutException)
        {
            // Got a complaint the old error was a bit too patronizing. Hopefully this is better?
            await Reply($"{Emojis.Error} Operation timed out, sorry. Try again, perhaps?");
        }
        catch (TaskCanceledException)
        {
            // HTTP timeouts...
            await Reply($"{Emojis.Error} Operation timed out, please try again later.");
        }
    }

    /// <summary>
    /// Same as LookupContextFor, but skips flags / config checks.
    /// </summary>
    public LookupContext DirectLookupContextFor(SystemId systemId)
        => System?.Id == systemId ? LookupContext.ByOwner : LookupContext.ByNonOwner;

    public LookupContext LookupContextFor(SystemId systemId)
    {
        var hasPrivateOverride = this.MatchFlag("private", "priv");
        var hasPublicOverride = this.MatchFlag("public", "pub");

        if (hasPrivateOverride && hasPublicOverride)
            throw new PKError("Cannot match both public and private flags at the same time.");

        if (System?.Id != systemId)
        {
            if (hasPrivateOverride)
                throw Errors.NotOwnInfo;
            return LookupContext.ByNonOwner;
        }

        if (hasPrivateOverride)
            return LookupContext.ByOwner;
        if (hasPublicOverride)
            return LookupContext.ByNonOwner;

        return Config.ShowPrivateInfo
            ? LookupContext.ByOwner
            : LookupContext.ByNonOwner;
    }

    public IComponentContext Services => _provider;
}