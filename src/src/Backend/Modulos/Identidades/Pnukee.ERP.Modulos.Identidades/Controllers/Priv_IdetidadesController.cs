using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Pnukee.ERP.Core.BackEnd.Controllers;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Modulos.Identidades.Aplicacao;

namespace Pnukee.ERP.Modulos.Identidades.Controllers
{

    [Route("/v1/Identidades")]
    [Authorize]
    [ApiExplorerSettings(GroupName = "Identidades")]
    [APIPrivada()]
    public class Priv_IdetidadesController : SistemaController
    {
        private readonly ISistema _Sistema;

        public Priv_IdetidadesController(ISistema Sistema) : base(Sistema)
        {
            _Sistema = Sistema;
            this.Aplicacao = new IdentidadesAPP((Sistema)Sistema);
        }

        private IdentidadesAPP Aplicacao { get; set; }

        [HttpGet]
        [Route("obtersessaopelotoken")]
        //[Permissao("Operador", "Acesso")]
        public ResponseResult<RPModels.SessaoEx> ObterSessaoPeloToken([FromQuery, BindRequired] string Token)
        {
            var RetLogin = this.Aplicacao.ObterSessaoPeloToken(Token);
            if (!RetLogin)
            {
                return ResponseErro<RPModels.SessaoEx>(RetLogin.Exception);
            }

            return ResponseCreated(new RPModels.SessaoEx(RetLogin.Retorno));
        }

    }


}
