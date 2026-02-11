using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Utils;
using Pnukee.ERP.ErpMec.Recall.Models.Request;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.ERP.Interfaces.Exceptions;
using Swashbuckle.AspNetCore.Annotations;
using Model = Pnukee.ERP.ErpMec.Recall.Models.Response;
namespace Pnukee.ERP.ErpMec.Recall.Controllers
{
    public partial class RecallController
    {
        /// <summary>
        /// Obtem os recalls elegiveis para convocação
        /// </summary>
        [HttpGet]
        [Route("recalls")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseArrayResult<Model.RecallParaConvocacao[]> ObterRecallsOperacionais()
        {


            var RecallsParaConvocar = APP.ObterRecallsParaOperacao(Sessao.Cliente.RegistroID);
            return this.ResponseArray(RecallsParaConvocar.Select(x => new Model.RecallParaConvocacao(x)).ToArray());


        }

        /// <summary>
        /// Obtem uma análise da operação do recall
        /// </summary>
        [HttpGet]
        [Route("recall/{RecallID:int}/operacional")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.AnaliseDeConvocacao> ObterAnaliseDeConvocacao([FromRoute] int RecallID)
        {

            var Recall = APP.ObterRecallIdent(RecallID);

            if (Recall is null)
            {
                return this.ResponseNotFound<Model.AnaliseDeConvocacao>("Recall não localizado");
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.AnaliseDeConvocacao>("Recall não localizado.", false);
            }

            var AnaliseDeConvocacao = APP.ObterAnaliseDeConvocacao(Recall);

            return this.ResponseOk(new Model.AnaliseDeConvocacao(AnaliseDeConvocacao, APP.ObterOperadoresProvider(Sessao.Cliente.RegistroID))); ;


        }

        /// <summary>
        /// Obtem dados de convocação de um chassi
        /// </summary>
        [HttpGet]
        [Route("veiculo/{VeiculoID:int}")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.ConvocacaoModel> ObterConvocacao([FromRoute] int VeiculoID)
        {
            using var CN = APP.IniciarConexaoDeLote();

            var Veiculo = APP.ObterVeiculo(VeiculoID);
            if (Veiculo is null)
            {
                return this.ResponseNotFound<Model.ConvocacaoModel>("Veículo não localizado");
            }

            var Convocacao = APP.ObterConvocacaoDoVeiculo(Veiculo);
            if (Convocacao is null)
            {

                var Recall = APP.ObterRecall(Veiculo.RefIDs.RecallID);
                if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Veículo"))
                {
                    return ResponseNotFound<Model.ConvocacaoModel>("Veiculo não localizado.", false);
                }


                return this.ResponseOk(new Model.ConvocacaoModel(Recall, Veiculo, null, null, APP.ObterOperadoresProvider(Sessao.Cliente.RegistroID)));

            }

            if (!APP.ConfirmarPropriedade(Convocacao.Recall, Sessao.Cliente.RegistroID, "Veículo"))
            {
                return ResponseNotFound<Model.ConvocacaoModel>("Veiculo não localizado.", false);
            }

            return this.ResponseOk(new Model.ConvocacaoModel(Convocacao, APP.ObterOperadoresProvider(Sessao.Cliente.RegistroID)));

        }

        /// <summary>
        /// Inicia a convocação de um chassi
        /// </summary>
        [HttpPost]
        [Route("veiculo/{VeiculoID:int}/convocar")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(201, 401, 403, 404, 406, 500)]
        public ResponseResult<Model.ConvocacaoModel> IniciarConvocacao([FromRoute] int VeiculoID)
        {
            using var CN = APP.IniciarConexaoDeLote();

            var Veiculo = APP.ObterVeiculo(VeiculoID);
            if (Veiculo is null)
            {
                return this.ResponseNotFound<Model.ConvocacaoModel>("Veículo não localizado");
            }

            var Recall = APP.ObterRecallIdent(Veiculo.RefIDs.RecallID);
            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.ConvocacaoModel>("Veiculo não localizado.", false);
            }

            var ConvocacaoRet = APP.CriarConvocacao(Veiculo, Sessao.Operador.RegistroID);
            if (!ConvocacaoRet)
            {
                return ResponseException<Model.ConvocacaoModel>(ConvocacaoRet.Exception);
            }

            return this.ResponseOk(new Model.ConvocacaoModel(ConvocacaoRet.Retorno, APP.ObterOperadoresProvider(Sessao.Cliente.RegistroID)));

        }
        /// <summary>
        /// Inicia a convocação de um chassi
        /// </summary>
        [HttpPost]
        [Route("convocacao/{ConvocacaoID:int}/contatoefetuado/telefone/{ContatoID:int}")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(201, 401, 403, 404, 406, 500)]
        public ResponseResult<APIOk> InserirResultadoDeContato([FromRoute] int ConvocacaoID, [FromRoute] int ContatoID, ResultadoDeContatoInfo Params)
        {
            using var CN = APP.IniciarConexaoDeLote();

            var Convocacao = APP.ObterConvocacao(ConvocacaoID);
            if (Convocacao is null)
            {
                return ResponseNotFound<APIOk>("Convocação não localizada", false);
            }

            if (!APP.ConfirmarPropriedade(Convocacao.Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<APIOk>("Convocação nao localizada.", false);
            }

            var FuncParams = Params.ToDTO();
            if (FuncParams.Adicionais is Exception Ex)
            {
                return ResponseBadRequest<APIOk>(Ex);
            }

            var Ret = APP.ProcessarResultadoDoContato(Convocacao, ContatoID, Sessao.Operador.RegistroID, FuncParams);
            if (!Ret)
            {
                if (Ret.Exception is ERPException BREx)
                {
                    return ResponseBadRequest<APIOk>(Ret.Exception);
                }

                return ResponseErro<APIOk>(Ret.Exception, "Não foi possível processar o resultado do contato.");
            }

            return ResponseAPIOk();

        }
        /// <summary>
        /// Confirma um agendamento
        /// </summary>
        [HttpPost]
        [Route("agendamento/{AgendamentoID:int}/confirmar")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(201, 401, 403, 404, 406, 500)]
        public ResponseResult<APIOk> ConfirmarAgendamento([FromRoute] int AgendamentoID, ConfirmarAgendamento Params)
        {
            using var CN = APP.IniciarConexaoDeLote();

            var Agendamento = APP.ObterAgendamento(AgendamentoID);
            if (Agendamento is null)
            {
                return ResponseNotFound<APIOk>("Agendamento não localizado", false);
            }
            var Convocacao = APP.ObterConvocacao(Agendamento.RefIDs.ConvocacaoID);
            if (Convocacao is null)
            {
                return ResponseNotFound<APIOk>("Agendamento não localizado", false);
            }

            if (!APP.ConfirmarPropriedade(Convocacao.Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<APIOk>("Agendamento nao localizado.", false);
            }

            var AgendamentoConfirmParams = Params.ToDTO();
            var Ret = APP.ConfirmarAgendamento(Convocacao, Agendamento, AgendamentoConfirmParams, Sessao.Operador.RegistroID);
            if (!Ret)
            {
                if (Ret.Exception is ERPException BREx)
                {
                    return ResponseBadRequest<APIOk>(Ret.Exception);
                }

                return ResponseErro<APIOk>(Ret.Exception, "Não foi possível processar o resultado do agendamento.");
            }

            return ResponseAPIOk();

        }

        /// <summary>
        /// Efetua uma invalidação do agendamento
        /// </summary>
        [HttpPost]
        [Route("convocacao/{ConvocacaoID:int}/agendamento/{AgendamentoID:int}/invalidar")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(201, 401, 403, 404, 406, 500)]
        public ResponseResult<APIOk> InvalidarAgendamento([FromRoute] int ConvocacaoID, [FromRoute] int AgendamentoID, InvalidarAgendamentoInfo Params)
        {
            using var CN = APP.IniciarConexaoDeLote();

            var Convocacao = APP.ObterConvocacao(ConvocacaoID);
            if (Convocacao is null)
            {
                return ResponseNotFound<APIOk>("Convocação não localizada", false);
            }

            if (!APP.ConfirmarPropriedade(Convocacao.Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<APIOk>("Convocação nao localizada.", false);
            }

            if (Convocacao.Agendamentos.All(x => x.RegistroID != AgendamentoID))
            {
                return ResponseNotFound<APIOk>("Agendamento não localizado.", false);
            }

            var FuncParams = Params.ToDTO();
            if (FuncParams.Adicionais is Exception Ex)
            {
                return ResponseBadRequest<APIOk>(Ex);
            }

            var Ret = APP.InvalidarAgendamento(Convocacao, AgendamentoID, Sessao.Operador.RegistroID, FuncParams);
            if (!Ret)
            {
                if (Ret.Exception is ERPException BREx)
                {
                    return ResponseBadRequest<APIOk>(Ret.Exception);
                }

                return ResponseErro<APIOk>(Ret.Exception, "Não foi possível processar o resultado do contato.");
            }

            return ResponseAPIOk();

        }

        /// <summary>
        /// Adiciona uma observação à convocação
        /// </summary>
        [HttpPost]
        [Route("agendamento/{ConvocacaoID:int}/observacao")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(201, 401, 403, 404, 406, 500)]
        public ResponseResult<APIOk> AdicinarObservacao([FromRoute] int ConvocacaoID, [FromForm, Required] string Observacao)
        {
            using var CN = APP.IniciarConexaoDeLote();


            var Convocacao = APP.ObterConvocacao(ConvocacaoID);
            if (Convocacao is null)
            {
                return ResponseNotFound<APIOk>("Agendamento não localizado", false);
            }

            if (!APP.ConfirmarPropriedade(Convocacao.Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<APIOk>("Agendamento nao localizado.", false);
            }


            var Ret = APP.AdicionarObservacao(Convocacao, Sessao.Operador.RegistroID, Observacao);
            if (!Ret)
            {
                if (Ret.Exception is ERPException BREx)
                {
                    return ResponseBadRequest<APIOk>(Ret.Exception);
                }

                return ResponseErro<APIOk>(Ret.Exception, "Não foi possível adicionar observação à convocação.");
            }

            return ResponseAPIOk();

        }

        /// <summary>
        /// Emite o relatório final do veículo
        /// </summary>
        [HttpGet]
        [Route("veiculo/{VeiculoID:int}/relatorio")]
        [Permissao("permissao", "recall-operar")]
        [SwaggerOperation(Tags = new[] { "Recall - Operacional" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public async Task<IActionResult> RelatorioFinalVeiculo([FromRoute] int VeiculoID)
        {


            using var CN = APP.IniciarConexaoDeLote();

            var Veiculo = APP.ObterVeiculo(VeiculoID);
            if (Veiculo is null)
            {
                return this.ResponseNotFound<Model.ConvocacaoModel>("Veículo não localizado");
            }

            var Recall = APP.ObterRecallIdent(Veiculo.RefIDs.RecallID);
            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.ConvocacaoModel>("Veiculo não localizado.", false);
            }

            var FileRet = await APP.CriarRelatorioDoVeiculo(Veiculo, Request.Headers["Authorization"]);

            if (!FileRet.Sucesso)
            {
                Log.Error(FileRet.Exception, "Não foi possível gerar o PDF de relatório do veiculo {VeiculoID}", VeiculoID);
                return ResponseException<IResponseModel>(new ERPException("Falha gerando o relatório.", FileRet.Exception));
            }

            HttpContext.Response.Headers.Add("Cache-Control", "max-age=31557600");
            return this.File(FileRet.Retorno, MimeTypeMap.GetFileNameMimeType("file.pdf"), $"Relatório De Convocação do Veículo {VeiculoID}.pdf");
        }

    }
}
