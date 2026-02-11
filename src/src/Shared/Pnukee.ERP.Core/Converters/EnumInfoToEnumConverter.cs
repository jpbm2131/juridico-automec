using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Pnukee.ERP.Core.Converters
{
    public class EnumInfoToEnumJsonConverter<T> : ReadOnlyCustomJsonConverter<Enum> where T : Enum
    {
        public EnumInfoToEnumJsonConverter()
        {

        }

        #region Overrides of JsonConverter<Enum>

        /// <summary>Writes the JSON representation of the object.</summary>
        /// <param name="writer">The <see cref="T:Newtonsoft.Json.JsonWriter" /> to write to.</param>
        /// <param name="value">The value.</param>
        /// <param name="serializer">The calling serializer.</param>
        public override void WriteJson(JsonWriter writer, Enum value, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }

        /// <summary>Reads the JSON representation of the object.</summary>
        /// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> to read from.</param>
        /// <param name="objectType">Type of the object.</param>
        /// <param name="existingValue">The existing value of object being read. If there is no existing value then <c>null</c> will be used.</param>
        /// <param name="hasExistingValue">The existing value has a value.</param>
        /// <param name="serializer">The calling serializer.</param>
        /// <returns>The object value.</returns>
        public override Enum ReadJson(JsonReader reader, Type objectType, Enum existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject obj = JObject.Load(reader);
            var EnumID = (int)obj.Value<int>("valor");

            if (!Enum.IsDefined(typeof(T), EnumID))
            {
                throw new IndexOutOfRangeException($"O valor '{EnumID}' não faz parte do enum '{typeof(T).FullName}'");
            }

            return Enum.Parse(typeof(T), EnumID.ToString()) as Enum;

        }


        #endregion

        public override bool CanConvert(Type objectType)
        {
            return base.CanConvert(objectType) && typeof(T).FullName!.Equals(objectType.FullName);
        }


    }
}
