
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Pnukee.ERP.Web.Models
{
    public class APIRet<T>
    {
        public APIRet(string APIDataReturn) : this(APIDataReturn, Array.Empty<JsonConverter>())
        {
        }
        public APIRet(string APIDataReturn, params JsonConverter[] Converters)
        {
            var J = JObject.Parse(APIDataReturn);
            this.Sucesso = J.Value<bool>("sucesso");
            var Dados = J["data"]!.ToString();
            this.Data = JsonConvert.DeserializeObject<T>(Dados, Converters)!;
        }
        public bool Sucesso { get; set; }
        public T Data { get; set; }
    }
}
