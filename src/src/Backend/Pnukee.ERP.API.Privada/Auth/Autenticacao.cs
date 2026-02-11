using Pnukee.ERP.API.Security;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.API.Privada.Auth
{

    public class Autenticacao : TokenParser
    {
        private Sistema Sistema { get; }

        public Autenticacao(ISistema Sistema)
        {
            this.Sistema = (Sistema)Sistema;
        }

        #region Overrides of TokenParser

        protected override bool ValidarToken(string Token)
        {

            return Token.Equals(Sistema.Configs.Keys.PrivateToken);


        }

        #endregion
    }
}
