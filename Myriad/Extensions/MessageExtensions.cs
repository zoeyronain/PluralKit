using Myriad.Gateway;
using Myriad.Types;

namespace Myriad.Extensions;

public static class MessageExtensions
{
    public static string BaseWebUrl { get; set; } = "https://web.fluxer.app";

    public static string JumpLink(this Message msg) =>
        $"{BaseWebUrl}/channels/{msg.GuildId}/{msg.ChannelId}/{msg.Id}";

    public static string JumpLink(this MessageReactionAddEvent msg) =>
        $"{BaseWebUrl}/channels/{msg.GuildId}/{msg.ChannelId}/{msg.MessageId}";
}