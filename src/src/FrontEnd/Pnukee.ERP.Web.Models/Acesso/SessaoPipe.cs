using Newtonsoft.Json;
using Pnukee.ERP.Web.Models.Identidades;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.Web.Models.Acesso
{
    public class SessaoPipe : ISessao
    {

        public SessaoPipe(string Token, string CriptoKey)
        {

            var JToken = Crypto.Decrypt(Token, CriptoKey);
            JsonConvert.PopulateObject(JToken, this);
            this.Token = Token;


        }

        private SessaoPipe()
        {

        }
        #region Implementation of ISessao

        public Operador Operador { get; set; }
        public string Token { get; }
        public Cliente Cliente { get; set; }

        #endregion

        public static string CriarToken(ISessao Sessao, string CriptoKey)
        {

            var SessaoPipe = new SessaoPipe()
            {
                Cliente = Sessao.Cliente,
                Operador = Sessao.Operador,
            };

            return Crypto.Encrypt(JsonConvert.SerializeObject(SessaoPipe), CriptoKey);

        }
    }
}
