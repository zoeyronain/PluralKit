using System.Text.Json;

using Myriad.Extensions;

using PluralKit.Core;

using Serilog;

namespace PluralKit.Bot;

public static class FluxerDiscoveryService
{
    public static async Task ResolveFluxerConfig(BotConfig config, ILogger logger)
    {
        // Normalize empty/whitespace strings to null
        if (string.IsNullOrWhiteSpace(config.DiscordBaseUrl)) config.DiscordBaseUrl = null;
        if (string.IsNullOrWhiteSpace(config.GatewayUrl)) config.GatewayUrl = null;
        if (string.IsNullOrWhiteSpace(config.WebClientBaseUrl)) config.WebClientBaseUrl = null;
        if (string.IsNullOrWhiteSpace(config.InviteBaseUrl)) config.InviteBaseUrl = null;

        if (string.IsNullOrWhiteSpace(config.FluxerInstanceUrl))
        {
            if (config.WebClientBaseUrl != null)
            {
                PKMessageExt.BaseWebUrl = config.WebClientBaseUrl.TrimEnd('/');
                MessageExtensions.BaseWebUrl = config.WebClientBaseUrl.TrimEnd('/');
            }
            return;
        }

        var origin = config.FluxerInstanceUrl.TrimEnd('/');
        logger.Information("Discovering Fluxer instance configuration from {Origin}...", origin);

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            http.DefaultRequestHeaders.Add("User-Agent", "PluralKit/1.0");
            var discoveryUrl = $"{origin}/.well-known/fluxer";
            var resp = await http.GetAsync(discoveryUrl);
            if (resp.IsSuccessStatusCode)
            {
                var content = await resp.Content.ReadAsStringAsync();
                logger.Information("Fluxer discovery response: {Content}", content);

                using var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;
                JsonElement endpoints = default;
                var hasEndpoints = false;
                foreach (var prop in root.EnumerateObject())
                {
                    if (prop.Name.Equals("endpoints", StringComparison.OrdinalIgnoreCase))
                    {
                        endpoints = prop.Value;
                        hasEndpoints = true;
                        break;
                    }
                }

                if (hasEndpoints && endpoints.ValueKind == JsonValueKind.Object)
                {
                    string? GetEndpoint(params string[] names)
                    {
                        foreach (var name in names)
                        {
                            foreach (var p in endpoints.EnumerateObject())
                            {
                                if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                                {
                                    var val = p.Value.GetString();
                                    if (!string.IsNullOrWhiteSpace(val))
                                        return val;
                                }
                            }
                        }
                        return null;
                    }

                    var apiPublic = GetEndpoint("api_public", "apiPublic", "api");
                    var gateway = GetEndpoint("gateway", "ws", "websocket");
                    var app = GetEndpoint("app", "webapp", "web", "client");
                    var media = GetEndpoint("media");

                    if (!string.IsNullOrWhiteSpace(media))
                        UserExtensions.MediaBaseUrl = media.TrimEnd('/');

                    if (string.IsNullOrWhiteSpace(config.DiscordBaseUrl) && !string.IsNullOrWhiteSpace(apiPublic))
                    {
                        var api = apiPublic.TrimEnd('/');
                        config.DiscordBaseUrl = api.EndsWith("/v1") ? api : $"{api}/v1";
                    }

                    if (string.IsNullOrWhiteSpace(config.GatewayUrl) && !string.IsNullOrWhiteSpace(gateway))
                    {
                        config.GatewayUrl = gateway;
                    }

                    if (string.IsNullOrWhiteSpace(config.WebClientBaseUrl) && !string.IsNullOrWhiteSpace(app))
                    {
                        config.WebClientBaseUrl = app.TrimEnd('/');
                    }

                    if (string.IsNullOrWhiteSpace(config.InviteBaseUrl) && !string.IsNullOrWhiteSpace(app))
                    {
                        config.InviteBaseUrl = $"{app.TrimEnd('/')}/oauth2/authorize";
                    }

                    logger.Information("Fluxer discovery parsed: API={ApiUrl}, Gateway={GatewayUrl}, WebClient={WebClientUrl}",
                        config.DiscordBaseUrl, config.GatewayUrl ?? "(not specified in discovery, will resolve via /gateway/bot)", config.WebClientBaseUrl);
                }
                else
                {
                    logger.Warning("Fluxer discovery response did not contain an 'endpoints' object: {Content}", content);
                }
            }
            else
            {
                logger.Warning("Fluxer discovery endpoint {DiscoveryUrl} returned {StatusCode}, falling back to defaults",
                    discoveryUrl, resp.StatusCode);
            }
        }
        catch (Exception ex)
        {
            logger.Warning(ex, "Failed to query Fluxer discovery endpoint at {Origin}, falling back to defaults", origin);
        }

        // Fallbacks if discovery is not available or partial:
        if (string.IsNullOrWhiteSpace(config.DiscordBaseUrl))
        {
            config.DiscordBaseUrl = origin.EndsWith("/v1") ? origin : $"{origin}/api/v1";
        }

        if (string.IsNullOrWhiteSpace(config.WebClientBaseUrl))
        {
            config.WebClientBaseUrl = origin;
        }

        if (string.IsNullOrWhiteSpace(config.InviteBaseUrl))
        {
            config.InviteBaseUrl = $"{origin}/oauth2/authorize";
        }

        PKMessageExt.BaseWebUrl = config.WebClientBaseUrl.TrimEnd('/');
        MessageExtensions.BaseWebUrl = config.WebClientBaseUrl.TrimEnd('/');

        logger.Information("Configured Fluxer instance: API={ApiUrl}, Gateway={GatewayUrl}, WebClient={WebClientUrl}",
            config.DiscordBaseUrl, config.GatewayUrl ?? "(resolved via /gateway/bot)", config.WebClientBaseUrl);
    }
}
