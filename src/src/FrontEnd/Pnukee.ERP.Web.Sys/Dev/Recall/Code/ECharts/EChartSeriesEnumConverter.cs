using System;
using Newtonsoft.Json;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code.ECharts
{
    public class EChartSeriesTipoEnumConverter : JsonConverter<Enum>
    {
        #region Overrides of JsonConverter<Enum>

        public override void WriteJson(JsonWriter writer, Enum value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToNome().ToLowerInvariant());
        }

        public override Enum ReadJson(JsonReader reader, Type objectType, Enum existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }

        #endregion
    }
}
