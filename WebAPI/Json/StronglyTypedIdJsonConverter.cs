using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Primitives;

namespace WebAPI.Json;

public class StronglyTypedIdJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(StronglyTypedId).IsAssignableFrom(typeToConvert) && !typeToConvert.IsAbstract;
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        // The converter is a nested private class.
        return (JsonConverter)Activator.CreateInstance(
            typeof(StronglyTypedIdConverter<>).MakeGenericType(typeToConvert),
            BindingFlags.Instance | BindingFlags.Public,
            binder: null,
            args: null,
            culture: null)!;
    }

    private class StronglyTypedIdConverter<T> : JsonConverter<T> where T : StronglyTypedId
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String || !reader.TryGetGuid(out var guidValue))
            {
                throw new JsonException($"Unexpected token type or invalid GUID. Expected a string representing a GUID for type {typeof(T).Name}.");
            }
            
            // This relies on the record having a constructor that takes a Guid, which is standard for this project.
            return (T)Activator.CreateInstance(typeToConvert, guidValue)!;
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Value);
        }
    }
}