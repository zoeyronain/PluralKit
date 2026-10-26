using System.Text.Json;
using System.Text.Json.Serialization;

namespace Myriad.Serialization;

public class SnowflakeArrayJsonConverter: JsonConverter<ulong[]>
{
    public override ulong[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        var list = new List<ulong>();
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (reader.TokenType == JsonTokenType.String && ulong.TryParse(reader.GetString(), out var id))
                list.Add(id);
            else if (reader.TokenType == JsonTokenType.Number)
                list.Add(reader.GetUInt64());
        }

        return list.ToArray();
    }

    public override void Write(Utf8JsonWriter writer, ulong[] value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var id in value)
        {
            writer.WriteStringValue(id.ToString());
        }
        writer.WriteEndArray();
    }
}
