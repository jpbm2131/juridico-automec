using System.ComponentModel.DataAnnotations;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.BackEnd.Controllers;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.Atributos;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Modulos.Identidades.Aplicacao;
using Pnukee.ERP.Modulos.Identidades.Models.ResponseModels;

namespace Pnukee.ERP.Modulos.Identidades.Controllers
{

    [Route("/v1/Identidades")]
    [Authorize]
    public class IdentidadesController : APIAuthController
    {
        private readonly ISistema _Sistema;

        public IdentidadesController(ISistema Sistema) : base(Sistema)
        {

            _Sistema = Sistema;
            this.Aplicacao = new IdentidadesAPP((Sistema)Sistema);

        }

        public IdentidadesAPP Aplicacao { get; }


        /// <summary>
        /// Cria uma sessão de acesso
        /// </summary>
        [HttpPost]
        [Route("criarsessao")]
        [ResponseCodes(201, 400, 401, 500)]
        [AllowAnonymous]
        public ResponseResult<RPModels.Sessao> CriarSessao([FromForm] RQModels.Credenciais Params)
        {
            var RetLogin = this.Aplicacao.CriarSessao(new DTOs.Credenciais(Params.Usuario, Params.Senha));
            if (!RetLogin)
            {
                return ResponseErro<RPModels.Sessao>(RetLogin.Exception);
            }

            return ResponseCreated(new RPModels.Sessao(RetLogin.Retorno));

        }

        /// <summary>
        /// Destroi uma sessão de acesso
        /// </summary>
        [HttpGet]
        [Route("finalizarsessao")]
        [ResponseCodes(200, 401, 500)]
        public ResponseResult<APIOk> Logoff()
        {

            Aplicacao.Logoff(this.Sessao); ;
            return ResponseAPIOk();

        }

        /// <summary>
        /// Confirma se um username está disponível para uso
        /// </summary>
        [HttpGet]
        [Route("validarusername")]
        [ResponseCodes(200, 401, 500)]
        public ResponseResult<UsernameValido> ValidarUsername([FromQuery, Required] string Username, [FromQuery] int IgnorarParaID = 0)
        {

            var Ret = Aplicacao.ValidarUsername(Username, IgnorarParaID);
            if (Ret)
            {
                return ResponseOk(new UsernameValido()
                {
                    Valido = true
                });
            }

            return ResponseOk(new UsernameValido()
            {
                Motivo = Ret.Exception.Message
            });

        }

        /// <summary>
        /// Obtem o último acesso do operador
        /// </summary>
        [HttpGet]
        [Route("ultimoacesso/{OperadorID:int}")]
        [Permissao("permissao", ModosDeAgregacao.UMA_DAS_PERMISSOES, "recall-mgr-operadores", "juridico-mgr-operadores")]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<UltimoAcessoDoOperador> ObterUltimoAcesso([FromRoute] int OperadorID)
        {
            using var CN = Aplicacao.IniciarConexaoDeLote();

            var ClienteID = Sessao.Cliente.RegistroID;

            var Associacao = Aplicacao.ObterAssociacaoDoOperador(OperadorID, ClienteID);
            if (Associacao is null)
            {
                Log.AddVar("ClienteID", ClienteID)
                    .AddVar("OperadorID", OperadorID)
                    .Error("Associação cliente x operador não encontrada.");
                return this.ResponseNotFound<UltimoAcessoDoOperador>("Operador não localizado");
            }

            var OperadorInfo = Aplicacao.ObterOperadorInfo(OperadorID);

            var Ret = new UltimoAcessoDoOperador();
            if (!OperadorInfo.UltimoLogon.isNullDate())
            {
                Ret.UltimoAcesso = OperadorInfo.UltimoLogon.ToISO();
                Ret.Textual = OperadorInfo.UltimoLogon.Humanize(false);
            } else
            {
                Ret.Textual = "Nunca acessou.";
            }

            return ResponseOk(Ret);
        }


        /// <summary>
        /// Desconecta um operador
        /// </summary>
        [HttpGet]
        [Route("desconectar/{OperadorID:int}")]
        [Permissao("permissao", ModosDeAgregacao.UMA_DAS_PERMISSOES, "recall-mgr-operadores", "juridico-mgr-operadores")]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<APIOk> DesconectarOperador([FromRoute] int OperadorID)
        {
            using var CN = Aplicacao.IniciarConexaoDeLote();

            var ClienteID = Sessao.Cliente.RegistroID;

            var Associacao = Aplicacao.ObterAssociacaoDoOperador(OperadorID, ClienteID);
            if (Associacao is null)
            {
                Log.AddVar("ClienteID", ClienteID)
                    .AddVar("OperadorID", OperadorID)
                    .Error("Associação cliente x operador não encontrada.");
                return this.ResponseNotFound<APIOk>("Operador não localizado");
            }

            var Ret = Aplicacao.DesconectarOperador(OperadorID);
            if (!Ret)
            {
                ResponseException<APIOk>(new ERPException("Não foi possível desconectar o operador", Ret.Exception));
            }

            return this.ResponseAPIOk();

        }


        /// <summary>
        /// Desconecta um operador
        /// </summary>
        [HttpPatch]
        [Route("resetarsenha/{OperadorID:int}")]
        [Permissao("permissao", ModosDeAgregacao.UMA_DAS_PERMISSOES, "recall-mgr-operadores", "juridico-mgr-operadores")]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<APIOk> ResetarSenha([FromRoute] int OperadorID)
        {
            using var CN = Aplicacao.IniciarConexaoDeLote();

            var ClienteID = Sessao.Cliente.RegistroID;

            var Associacao = Aplicacao.ObterAssociacaoDoOperador(OperadorID, ClienteID);
            if (Associacao is null)
            {
                Log.AddVar("ClienteID", ClienteID)
                    .AddVar("OperadorID", OperadorID)
                    .Error("Associação cliente x operador não encontrada.");
                return this.ResponseNotFound<APIOk>("Operador não localizado");
            }

            var Ret = Aplicacao.ResetarSenha(OperadorID);
            if (!Ret)
            {
                ResponseException<APIOk>(new ERPException("Não foi possível redefinir a senha do operador", Ret.Exception));
            }

            return this.ResponseAPIOk();

        }

        /// <summary>
        /// Altera a senha
        /// </summary>
        [HttpPut]
        [Route("definirsenha")]
        [ResponseCodes(201, 400, 401, 500)]
        [AllowAnonymous]
        public ResponseResult<APIOk> DefinirSenha([FromForm, Requerido] string Senha)
        {

            if (!Sessao.RequerTrocaDeSenha)
            {
                return ResponseErro<APIOk>(new ERPException("Não é possivel definir a senha através deste endpoint pois o operador não está marcado para definição de senha."));
            }

            var RetSenha = this.Aplicacao.AlterarSenha(Sessao.Operador.RegistroID, Senha); ;
            if (!RetSenha)
            {
                return ResponseErro<APIOk>(RetSenha.Exception);
            }

            return ResponseAPIOk();

        }


    }



}
