using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Juridico.Models.Request;
using Pnukee.ERP.ErpMec.Juridico.Modulo;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.ERP.Interfaces.Exceptions;
using Swashbuckle.AspNetCore.Annotations;
using Model = Pnukee.ERP.ErpMec.Juridico.Models.Response;
using ParamModel = Pnukee.ERP.ErpMec.Juridico.Models.Request;
namespace Pnukee.ERP.ErpMec.Juridico.Controllers
{
    public partial class JuridicoController
    {

        #region Acesso


        /// <summary>
        /// Obtem perfis de operadores cadastrados
        /// </summary>
        [HttpGet]
        [Route("acesso/perfis")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseArrayResult<Model.PerfilDeOperador[]> ObterPerfis()
        {

            var Perfis = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterPerfisDoCliente(Sessao.Cliente.RegistroID, "Juridico");
            return ResponseArray(Perfis.Select(x => new Model.PerfilDeOperador(x)).ToArray());

        }

        /// <summary>
        /// Obtem perfis de operadores cadastrados
        /// </summary>
        [HttpPost]
        [Route("acesso/perfildeoperador")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(201, 400, 401, 403, 500)]
        public ResponseResult<Model.PerfilDeOperador> CriarPerfil(PerfilNovo Params)
        {

            var Perfil = new Interfaces.Modulos.PerfilDeOperador()
            {
                ClienteID = Sessao.Cliente.RegistroID,
                Modulo = "Juridico",
                Nome = Params.Nome,
            };

            var PerfilRet = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().CriarPerfilDeOperador(Perfil);
            if (!PerfilRet)
            {
                return ResponseException<Model.PerfilDeOperador>(PerfilRet.Exception);
            }
            return ResponseCreated(new Model.PerfilDeOperador(PerfilRet.Retorno));

        }

        /// <summary>
        /// Altera uma permissão de perfil de operador
        /// </summary>
        [HttpPatch]
        [Route("acesso/perfildeoperador/{PerfilID:int}/permissao")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(200, 400, 401, 403, 404, 500)]
        public ResponseResult<Model.PerfilDeOperador> AlterarPermissao([FromRoute] int PerfilID, ParamModel.AlteracaoDePermissaInfo Params)
        {

            using var CN = APP.IniciarConexaoDeLote();

            var Perfil = APP.ObterPerfilDeOperador(PerfilID);
            if (Perfil is null || !APP.ConfirmarPropriedade(Perfil, Sessao.Cliente.RegistroID, "PerfilDeOperador"))
            {
                return ResponseNotFound<Model.PerfilDeOperador>();
            }

            var ModuloPermissoes = new ModuloSource().ObterListaDePermissoes();

            if (!ModuloPermissoes.Any(x => x.Permissao.Equals(Params.Permissao, StringComparison.OrdinalIgnoreCase)))
            {
                return ResponseBadRequest<Model.PerfilDeOperador>(new ERPException("A permissão especificada é inválida"));
            }

            var Ret = APP.AlterarPermissaoDoPerfil(Perfil, Params.Permissao, Params.Habilidada);
            if (!Ret)
            {
                return ResponseErro<Model.PerfilDeOperador>(new ERPException("Ocorreu um erro alterando a permissão", Ret.Exception));
            }

            return ResponseOk(new Model.PerfilDeOperador(Perfil));


        }


        /// <summary>
        /// Altera um perfil de operador
        /// </summary>
        [HttpPatch]
        [Route("acesso/perfildeoperador/{PerfilID:int}")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(200, 400, 401, 403, 404, 500)]
        public ResponseResult<Model.PerfilDeOperador> AlterarPerfil([FromRoute] int PerfilID, ParamModel.PerfilDeOperador Params)
        {

            using var CN = APP.IniciarConexaoDeLote();

            var Perfil = APP.ObterPerfilDeOperador(PerfilID);
            if (Perfil is null || !APP.ConfirmarPropriedade(Perfil, Sessao.Cliente.RegistroID, "PerfilDeOperador"))
            {
                return ResponseNotFound<Model.PerfilDeOperador>();
            }

            Perfil.Nome = Params.Nome;
            var Ret = APP.AlterarPerfilDeOperador(Perfil);
            if (!Ret)
            {
                return ResponseErro<Model.PerfilDeOperador>(new ERPException("Ocorreu um erro alterando o perfil", Ret.Exception));
            }

            return ResponseOk(new Model.PerfilDeOperador(Perfil));


        }
        /// <summary>
        /// Cadastra um novo operador
        /// </summary>
        [HttpPost]
        [Route("acesso/operador")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(201, 400, 401, 403, 500)]
        public ResponseResult<Model.Operador> CadastrarOperador(ParamModel.NovoOperador Params)
        {
            using var CN = APP.IniciarConexaoDeLote();

            var NovoOperador = Params.ToDTO(Sessao.Cliente.RegistroID);

            if (Params.PerfilID is > 0)
            {
                var Perfil = APP.ObterPerfilDeOperador(Params.PerfilID.Value);
                if (Perfil is null || !APP.ConfirmarPropriedade(Perfil, Sessao.Cliente.RegistroID, "PerfilDeOperador"))
                {
                    return ResponseBadRequest<Model.Operador>(new ERPBadRequestException("O perfil informado não existe"));
                }

                NovoOperador.Perfil = Perfil;
            }

            var DefsRet = APP.CadastrarOperador(NovoOperador);

            CN.Dispose();

            if (!DefsRet)
            {
                return ResponseException<Model.Operador>(DefsRet.Exception);
            }

            return ResponseCreated(new Model.Operador(DefsRet.Retorno));
        }

        /// <summary>
        /// Exclui um perfil de operador
        /// </summary>
        [HttpDelete]
        [Route("acesso/perfildeoperador/{PerfilID:int}")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.PerfilDeOperador> ExcluirPerfil([FromRoute] int PerfilID)
        {

            using var CN = APP.IniciarConexaoDeLote();

            var Perfil = APP.ObterPerfilDeOperador(PerfilID);
            if (Perfil is null || !APP.ConfirmarPropriedade(Perfil, Sessao.Cliente.RegistroID, "PerfilDeOperador"))
            {
                return ResponseNotFound<Model.PerfilDeOperador>();
            }

            var Ret = APP.ExcluirPerfilDeOperador(Perfil);
            if (!Ret)
            {
                return ResponseErro<Model.PerfilDeOperador>(new ERPException("Ocorreu um erro Excluindo o perfil", Ret.Exception));
            }

            return ResponseOk(new Model.PerfilDeOperador(Perfil));


        }

        /// <summary>
        /// Obter os dados de licença
        /// </summary>
        [HttpGet]
        [Route("acesso/licenciamento")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseResult<Model.LicenciamentoOperadores> ObterLicenciamento()
        {

            using var CN = APP.IniciarConexaoDeLote();

            var Licenciamento = APP.ObterLicenciamentoDeOperadores(Sessao.Cliente.RegistroID);
            return ResponseOk(new Model.LicenciamentoOperadores(Licenciamento));


        }

        /// <summary>
        /// Obter os operadores do módulo
        /// </summary>
        [HttpGet]
        [Route("acesso/operadores")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ApiExplorerSettings(GroupName = "Juridico")]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseArrayResult<Model.Operador[]> ObterOperadoresDoModulo()
        {

            using var CN = APP.IniciarConexaoDeLote();

            var Operadores = APP.ObterDefinicoesDeOperadoresDoModulo(Sessao.Cliente.RegistroID);
            return ResponseArray(Operadores.Where(x => x.Operador.ClasseDeAcesso <= Sessao.ClasseDeAcesso).OrderBy(x => x.Operador.Nome).Select(x => new Model.Operador(x)).ToArray());

        }

        /// <summary>
        /// Altera um operador
        /// </summary>
        [HttpPut]
        [Route("acesso/{OperadorID:int}")]
        [Permissao("permissao", "juridico-mgr-operadores")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" })]
        [ResponseCodes(200, 400, 401, 403, 404, 500)]
        public ResponseResult<Model.Operador> EditarOperador([FromRoute] int OperadorID, ParamModel.Operador Params)
        {
            using var CN = APP.IniciarConexaoDeLote();

            var ClienteID = Sessao.Cliente.RegistroID;
            var Associacao = APP.ObterAssociacaoDoOperador(OperadorID, ClienteID);
            if (Associacao is null)
            {
                Log.AddVar("ClienteID", ClienteID)
                    .AddVar("OperadorID", OperadorID)
                    .AddVar("Params", Params)
                    .Error("Associação cliente x operador não encontrada.");
                return this.ResponseNotFound<Model.Operador>("Operador não localizado");
            }


            var OperadoresDef = APP.ObterDefinicoesDeOperadoresDoModulo(ClienteID);
            var Operador = OperadoresDef.FirstOrDefault(x => x.Operador.RegistroID.Equals(OperadorID));
            if (Operador is null)
            {
                Log.AddVar("ClienteID", ClienteID)
                    .AddVar("OperadorID", OperadorID)
                    .AddVar("Params", Params)
                    .Error("Operador não localizado.");
                return this.ResponseNotFound<Model.Operador>("Operador não localizado");
            }

            var UsernameOk = APP.ValidarEmailDeUsername(Params.Email, OperadorID);
            if (!UsernameOk)
            {
                Log.AddVar("ClienteID", ClienteID)
                    .AddVar("OperadorID", OperadorID)
                    .AddVar("Username", OperadorID)
                    .AddVar("Params", Params)
                    .Error("Operador não localizado.");
                return this.ResponseNotFound<Model.Operador>("O email já está em uso por outro operador");
            }

            var Ret = APP.SalvarOperador(ClienteID, Params.ToDTO(ClienteID), Operador);

            if (!Ret)
            {
                if (Ret.Exception is ERPWStatusException ERPWs)
                {
                    ResponseException<APIOk>(new ERPWStatusException(ERPWs.HttpStatus, "Não foi possível salvar as alterações do operador", Ret.Exception));
                } else
                {
                    ResponseException<APIOk>(new ERPException("Não foi possível salvar as alterações do operador", Ret.Exception));
                }


            }

            return this.ResponseOk(new Model.Operador(Ret.Retorno));

        }
        #endregion
    }
}
