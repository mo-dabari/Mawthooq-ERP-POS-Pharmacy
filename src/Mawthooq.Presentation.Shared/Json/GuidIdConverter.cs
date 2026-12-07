using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Mawthooq.Presentation.Shared.Json
{
    /// <summary>
    /// Reads/writes an Id DTO (a record wrapping a Guid) as a plain GUID string.
    /// "productId": "3fa85f64-..."  instead of  "productId": { "value": "3fa85f64-..." }.
    /// </summary>
    public sealed class GuidIdConverter<T>(Func<Guid, T> create, Func<T, Guid> getValue)
        : JsonConverter<T> where T : class
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String || !reader.TryGetGuid(out var guid))
                throw new JsonException($"Expected a GUID string for {typeof(T).Name}.");

            return create(guid);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            => writer.WriteStringValue(getValue(value));
    }
}
