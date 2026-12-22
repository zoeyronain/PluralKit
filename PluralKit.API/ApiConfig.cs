namespace PluralKit.API;

public class ApiConfig
{
    public int Port { get; set; } = 5000;

    // Only answer on localhost. Use this with TrustAuth when the Rust API runs next to this one.
    public bool LocalOnly { get; set; } = false;
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string FluxerApiUrl { get; set; } = "https://api.fluxer.app/v1";
    public bool TrustAuth { get; set; } = false;
    public string? AvatarServiceUrl { get; set; }
    public bool SearchGuildSettings = false;
}