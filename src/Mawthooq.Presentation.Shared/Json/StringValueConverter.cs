using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Mawthooq.Presentation.Shared.Json
{
    /// <summary>
    /// Reads/writes a single-string wrapper DTO (for example SkuDto) as a plain JSON string.
    /// </summary>
    public sealed class StringValueConverter<T>(Func<string, T> create, Func<T, string> getValue)
        : JsonConverter<T> where T : class
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
                throw new JsonException($"Expected a string for {typeof(T).Name}.");

            return create(reader.GetString()!);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            => writer.WriteStringValue(getValue(value));
    }
}
