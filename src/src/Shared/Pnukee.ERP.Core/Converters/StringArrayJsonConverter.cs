using Newtonsoft.Json;

namespace Pnukee.ERP.Core.Converters
{
    public class StringArrayJsonConverter : JsonConverter<string[]>
    {
        #region Overrides of JsonConverter<string[]>

        public override void WriteJson(JsonWriter writer, string[] value, JsonSerializer serializer)
        {
            writer.WriteValue(string.Join(",", value.ToString()));
        }

        public override string[] ReadJson(JsonReader reader, Type objectType, string[] existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var CurVal = (string)reader.Value;

            return CurVal.Split(',');

        }

        #endregion
    }
}
