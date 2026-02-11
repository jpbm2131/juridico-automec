using Newtonsoft.Json;

namespace Pnukee.ERP.Core.Converters;

public abstract class ReadOnlyCustomJsonConverter<T> : JsonConverter
{
    public sealed override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotSupportedException();
    }


    public abstract void WriteJson(JsonWriter writer, T value, JsonSerializer serializer);


    public sealed override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        bool flag = existingValue == null;
        if (!flag && !(existingValue is T))
        {
            throw new JsonSerializationException($"Converter cannot read JSON with the specified existing value. {typeof(T)} is required.");
        }

        return ReadJson(reader, objectType, flag ? default(T) : ((T)existingValue), !flag, serializer);
    }


    public abstract T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer);

    public override bool CanConvert(Type objectType)
    {
        return typeof(T).IsAssignableFrom(objectType);
    }
}