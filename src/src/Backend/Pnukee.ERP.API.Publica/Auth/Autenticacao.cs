using Pnukee.ERP.API.Security;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.API.Publica.Auth
{
    public class Autenticacao : TokenParser, ISessaoProvider
    {
        private Sistema Sistema { get; }

        public Autenticacao(ISistema Sistema)
        {
            this.Sistema = (Sistema)Sistema;
        }

        public ISessao Sessao { get; private set; }
        #region Overrides of AutenticadorDeToken

        protected override bool ValidarToken(string Token)
        {

            var SessaoRet = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterSessaoPeloToken(Token);
            if (!SessaoRet.Sucesso) return false;

            this.Sessao = SessaoRet.Retorno;

            return SessaoRet.Sucesso;

        }

        #endregion

        #region Implementation of ISessaoProvider

        public ISessao ObterSessao()
        {

            return this.Sessao;
        }

        #endregion
    }
}