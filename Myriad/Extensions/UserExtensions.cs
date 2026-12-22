using Myriad.Types;

namespace Myriad.Extensions;

public static class UserExtensions
{
    public static string MediaBaseUrl { get; set; } = "https://fluxerusercontent.com";

    public static string Mention(this User user) => $"<@{user.Id}>";

    public static string AvatarUrl(this User user, string? format = "png", int? size = 128) =>
        $"{MediaBaseUrl}/avatars/{user.Id}/{user.Avatar}.{format}?size={size}";

    public static string GuildAvatarUrl(this User user, ulong guildId, string avatar) =>
        $"{MediaBaseUrl}/guilds/{guildId}/users/{user.Id}/avatars/{avatar}.png";
}