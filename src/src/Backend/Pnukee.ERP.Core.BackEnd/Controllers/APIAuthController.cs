using System.Net.Http.Headers;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Core.BackEnd.Controllers
{
    public abstract class APIAuthController : SistemaController
    {
        private ISessao _Sessao;

        protected APIAuthController(ISistema Sistema) : base(Sistema)
        {
        }

        public ISessao Sessao
        {
            get
            {
                if (_Sessao == null)
                {

                    var AuthHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
                    if (!AuthHeader.Parameter.IsNullOrEmpty())
                    {
                        var SessaoRet = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterSessaoPeloToken(AuthHeader.Parameter);
                        if (SessaoRet)
                        {
                            _Sessao = SessaoRet.Retorno;
                        }

                    }

                }

                return _Sessao;
            }
        }

    }
}
