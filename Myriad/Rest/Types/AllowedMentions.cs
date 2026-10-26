using System.Text.Json.Serialization;

using Myriad.Serialization;

namespace Myriad.Rest.Types;

public record AllowedMentions
{
    [JsonConverter(typeof(JsonSnakeCaseStringEnumConverter))]
    public enum ParseType
    {
        Roles,
        Users,
        Everyone
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ParseType[]? Parse { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonConverter(typeof(SnowflakeArrayJsonConverter))]
    public ulong[]? Users { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonConverter(typeof(SnowflakeArrayJsonConverter))]
    public ulong[]? Roles { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? RepliedUser { get; set; }
}
