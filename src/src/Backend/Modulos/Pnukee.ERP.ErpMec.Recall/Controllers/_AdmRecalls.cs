using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net.Cadastal.Locais;
using Swashbuckle.AspNetCore.Annotations;
using Model = Pnukee.ERP.ErpMec.Recall.Models.Response;
using ParamModel = Pnukee.ERP.ErpMec.Recall.Models.Request;
namespace Pnukee.ERP.ErpMec.Recall.Controllers
{
    public partial class RecallController
    {
        /// <summary>
        /// Obtem um recall
        /// </summary>
        [HttpGet]
        [Route("admin/recall/{RecallID:int}")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin" })]
        [ResponseCodes(200, 401, 404, 500)]
        public ResponseResult<Model.RecallAdmin> ObterRecallAdmin([FromRoute] int RecallID)
        {

            var Processo = APP.ObterRecall(RecallID);
            if (Processo is null)
            {
                return ResponseNotFound<Model.RecallAdmin>("Recall não localizado.");
            }

            if (!APP.ConfirmarPropriedade(Processo, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.RecallAdmin>("Recall não localizado.", false);
            }

            return ResponseOk(new Model.RecallAdmin(Processo));

        }


        /// <summary>
        /// Obtem recalls cadastrados
        /// </summary>
        [HttpGet]
        [Route("Admin/recalls")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin" })]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseResult<Model.ListaDeRecall> ObterRecalls()
        {

            var Recalls = APP.ObterRecallsDoCliente(Sessao.Cliente.RegistroID);
            return ResponseOk(new Model.ListaDeRecall(Recalls));

        }

        /// <summary>
        /// cadastra um novo recall
        /// </summary>
        [HttpPost]
        [Route("admin/recall")]
        [Permissao("permissao", "recall-cadastrar-recall")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin" })]
        [ResponseCodes(201, 400, 401, 403, 404, 500)]
        public ResponseResult<Model.RecallAdmin> CriarRecall(ParamModel.RecallNovo Params)
#pragma warning restore CS1591
        {

            if (APP.ChecarRecallExistePeloCodigo(Params.Codigo, Sessao.Cliente.RegistroID))
            {
                return ResponseBadRequest<Model.RecallAdmin>(new UIERPWStatusException(400, $"Já existem um recall cadastrado com o código {Params.Codigo.Replace(" ", "")}."));
            }


            var DTORecall = Params.ObterDTO();
            DTORecall.ClienteID = Sessao.Cliente.RegistroID;

            var Ret = APP.CriarNovoRecall(this.Sessao, DTORecall, Params.ArquivosCodes);
            if (!Ret)
            {
                return ResponseException<Model.RecallAdmin>(Ret.Exception);
            }

            using var BDCn = APP.IniciarConexaoDeLote();
            return ResponseCreated(new Model.RecallAdmin(Ret.Retorno));

        }


        /// <summary>
        /// Altera os dados cadastrais de um recall
        /// </summary>
        [HttpPut]
        [Route("Admin/recall/{RecallID:int}")]
        [Permissao("permissao", "recall-editar-recall")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin" })]
        [ResponseCodes(200, 400, 401, 403, 404, 500)]
        public ResponseResult<Model.RecallAdmin> AtualizarRecall([FromRoute] int RecallID, ParamModel.Recall Params)
        {

            using var BDCn = APP.IniciarConexaoDeLote();

            var Recall = APP.ObterRecall(RecallID);
            if (Recall is null)
            {
                return ResponseNotFound<Model.RecallAdmin>("Recall não localizado.");
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.RecallAdmin>("Recall não localizado.", false);
            }

            if (APP.ChecarRecallExistePeloCodigo(Recall.Codigo, Sessao.Cliente.RegistroID, Recall.RegistroID))
            {
                return ResponseErro<Model.RecallAdmin>(new UIERPWStatusException(400, $"Já existem um recall cadastrado com o código {Recall.Codigo.Replace(" ", "")}."));
            }


            var Ret = APP.AtualizarRecall(Recall, Params.ObterDTO());
            if (!Ret)
            {
                return ResponseException<Model.RecallAdmin>(Ret.Exception);
            }

            return ResponseOk(new Model.RecallAdmin(Ret.Retorno));

        }


        /// <summary>
        /// Obtem o status da ultima lista do recall
        /// </summary>
        [HttpGet]
        [Route("Admin/recall/{RecallID:int}/lista/status")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin", "Recall - Lista de Chassi" })]
        [ResponseCodes(200, 401, 404, 500)]
        public ResponseResult<Model.StatusDeLista> ObterStatusDaListaDoRecall([FromRoute] int RecallID)
        {

            var Recall = APP.ObterRecallIdent(RecallID);
            if (Recall is null)
            {
                return this.ResponseNotFound<Model.StatusDeLista>("Recall não localizado");
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.StatusDeLista>("Recall não localizado.", false);
            }

            return ResponseOk(new Model.StatusDeLista(APP.ObterStatusDaListaDeRecall(Recall)));

        }

        /// <summary>
        /// Efetua upload de um arquivo excel contendo a lista de chassi para o recall
        /// </summary>
        [HttpPost]
        [Route("Admin/recall/{RecallID:int}/lista")]
        [Permissao("permissao", "recall-lista-mgr")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin", "Recall - Lista de Chassi" })]
        [ResponseCodes(201, 401, 403, 404, 500)]
        public ResponseResult<Model.StatusDeLista> GerarListaDoExcel([FromRoute] int RecallID, [Required] IFormFile Arquivo)
        {

            var Recall = APP.ObterRecallIdent(RecallID);

            if (Recall is null)
            {
                return this.ResponseNotFound<Model.StatusDeLista>("Recall não localizado");
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.StatusDeLista>("Recall não localizado.", false);
            }

            var Ret = APP.CriarListaDeRecall(Recall, Arquivo, Sessao.Operador.RegistroID);
            if (!Ret)
            {
                if (Ret.Exception is UIERPException)
                {
                    return ResponseErro<Model.StatusDeLista>(Ret.Exception);
                }
                return ResponseErro<Model.StatusDeLista>(new UIERPWStatusException(500, "Ocorreu um erro processando a lista", "Não foi possível processar a lista do arquivo enviado.", Ret.Exception));
            }

            return ResponseCreated(new Model.StatusDeLista(Ret.Retorno.Status));
        }


        /// <summary>
        /// Obtem a lista do recall
        /// </summary>
        [HttpGet]
        [Route("admin/recall/{RecallID:int}/lista/analise")]
        [Permissao("permissao", "recall-lista-mgr")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin", "Recall - Lista de Chassi" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.AnaliseDeLista> ObterAnaliseDeLista([FromRoute] int RecallID)
        {

            var Recall = APP.ObterRecallIdent(RecallID);
            if (Recall is null)
            {
                return this.ResponseNotFound<Model.AnaliseDeLista>("Recall não localizado");
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.AnaliseDeLista>("Recall não localizado.", false);
            }

            var AnaliseResult = APP.ObterAnaliseDeLista(Recall);
            if (AnaliseResult is null)
            {
                return this.ResponseNotFound<Model.AnaliseDeLista>("Lista não localizada para este recall");
            }

            return ResponseOk(new Model.AnaliseDeLista(AnaliseResult, APP.ObterOperadoresProvider(Sessao.Cliente.RegistroID)));

        }

        /// <summary>
        /// Inicia uma convocação de um lote de chassi por cidade
        /// </summary>
        [HttpPost]
        [Route("recall/{RecallID:int}/lista/autorizarconvocacao")]
        [Permissao("permissao", "recall-lista-mgr")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin", "Recall - Lista de Chassi" })]
        [ResponseCodes(200, 400, 401, 403, 404, 500)]
        public ResponseResult<APIOk> ConvocarCidade([FromRoute] int RecallID, ParamModel.ConvocacaoDeCidade Params)
        {

            var Recall = APP.ObterRecallIdent(RecallID);

            if (Recall is null)
            {
                return this.ResponseNotFound<APIOk>("Recall não localizado");
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<APIOk>("Recall não localizado.", false);
            }

            var ConvocacaResult = APP.AutorizarConvocacaoDaCidade(Recall, UFs.ObterUF(Params.UF), Params.Cidade, Sessao.Operador.RegistroID);
            if (!ConvocacaResult)
            {
                return this.ResponseErro<APIOk>(ConvocacaResult.Exception);
            }

            return ResponseAPIOk();

        }

        /// <summary>
        /// Obtem a lista do recall
        /// </summary>
        [HttpGet]
        [Route("admin/recall/consultas/extrato")]
        [Permissao("permissao", "recall_consultar_billings")]
        [SwaggerOperation(Tags = new[] { "Recall - Admin" })]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseResult<Model.ExtratoDeConsultas> ObterExtratoDeConsultas()
        {


            var Extrato = APP.ObterExtratoDeConsulta(Sessao.Cliente.RegistroID);
            return ResponseOk(new Model.ExtratoDeConsultas(Extrato));

        }
    }
}
