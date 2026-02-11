using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net.Cadastal.Docs;

namespace Pnukee.ERP.Core.Converters
{
    public class UDocJsonConverter : JsonConverter<UDoc>
    {
        #region Overrides of JsonConverter<UDoc>

        public override void WriteJson(JsonWriter writer, UDoc value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override UDoc ReadJson(JsonReader reader, Type objectType, UDoc existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var obj = JObject.Load(reader);
            var Numero = obj.Value<string>("numero");
            return UDoc.TryParse(Numero);
        }

        #endregion
    }
}
