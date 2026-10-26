using System.Text.Json.Serialization;

namespace Myriad.Gateway;

public record GatewayIdentify
{
    public string Token { get; init; }
    public ConnectionProperties Properties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Compress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LargeThreshold { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ShardInfo? Shard { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GatewayIntent? Intents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GatewayStatusUpdate? Presence { get; init; }

    public record ConnectionProperties
    {
        [JsonPropertyName("os")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Os { get; init; }

        [JsonPropertyName("browser")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Browser { get; init; }

        [JsonPropertyName("device")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Device { get; init; }

        [JsonPropertyName("e2ee_capable")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? E2eeCapable { get; init; }

        [JsonPropertyName("$os")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? DollarOs { get; init; }

        [JsonPropertyName("$browser")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? DollarBrowser { get; init; }

        [JsonPropertyName("$device")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? DollarDevice { get; init; }
    }
}
