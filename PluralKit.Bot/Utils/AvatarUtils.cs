using Myriad.Extensions;

namespace PluralKit.Bot;

public static class AvatarUtils
{
    public static bool IsAttachmentUrl(string? url) =>
        url != null && url.StartsWith($"{UserExtensions.MediaBaseUrl}/attachments/", StringComparison.OrdinalIgnoreCase);
}
