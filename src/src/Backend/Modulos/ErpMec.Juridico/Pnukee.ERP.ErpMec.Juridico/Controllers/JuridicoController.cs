using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Utils;
using Pnukee.ERP.Interfaces.Atributos;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Swashbuckle.AspNetCore.Annotations;
using Model = Pnukee.ERP.ErpMec.Juridico.Models.Response;
using ParamModel = Pnukee.ERP.ErpMec.Juridico.Models.Request;

namespace Pnukee.ERP.ErpMec.Juridico.Controllers
{
#pragma warning disable CS1591
    [Route("/v1/juridico")]
    [Authorize]
    public partial class JuridicoController : JuridicoAuthControllerBase
    {
        public JuridicoController(ISistema Sistema) : base(Sistema)
        {
        }

        #region Processos

        /// <summary>
        /// Cadastra um novo processo
        /// </summary>
        [HttpPost]
        [Route("processo")]
        [Permissao("permissao", "juridico-cadastrar-processo")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Processos" })]
        [ResponseCodes(201, 400, 401, 403, 500)]
        public ResponseResult<Model.Processo> CriarProcesso(ParamModel.ProcessoNovo Processo)
        {
            List<string> Erros = new();
            if (Processo.Partes.SafeCount() < 2)
            {
                Erros.Add("O parâmetro Partes deve conter 2 ou mais partes");
            }

            if (Processo.Audiencia is not null)
            {
                if (Processo.Audiencia.Data.isNullDate())
                {
                    Erros.Add("A data da audiência deve ser especificada.");
                }

                if (Processo.Audiencia.Hora.IsNullOrEmpty())
                {
                    Erros.Add("A hora da audiência deve ser especificada.");
                }
            }

            if (APP.ChecarProcessoExistePeloNumero(Processo.Numero, Sessao.Cliente.RegistroID))
            {
                return ResponseErro<Model.Processo>(new UIERPWStatusException(400, $"Já existem um processo cadastrado com o número {Processo.Numero.Replace(" ", "")}."));
            }

            if (Erros.Count > 0)
            {
                return ResponseBadRequest<Model.Processo>(new ValidacaoErrorsException(Erros.ToArray()));
            }

            var DTOProcesso = Processo.ObterDTO();
            DTOProcesso.ClienteID = Sessao.Cliente.RegistroID;

            var Ret = APP.CriarNovoProcesso(this.Sessao, DTOProcesso, Processo.ArquivosCodes);
            if (!Ret)
            {
                return ResponseException<Model.Processo>(Ret.Exception);
            }

            using var BDCn = APP.IniciarConexaoDeLote();
            return ResponseCreated(new Model.Processo(Ret.Retorno, APP.ObterOperadoresSource(), APP));
        }

        /// <summary>
        /// Obtem um processo
        /// </summary>
        [HttpGet]
        [Route("processo/checarduplicidade")]
        [Permissao("permissao", "juridico-visualizar-processos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Processos" })]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseResult<Model.ProcessoExiste> ChecarDuplicidade([FromQuery, Requerido] string Numero)
        {
            using var CN = APP.IniciarConexaoDeLote();
            var Existe = APP.ChecarSeExiste(Numero, Sessao.Cliente.RegistroID);

            return ResponseOk(new Model.ProcessoExiste()
            {
                Existe = Existe
            });
        }

        /// <summary>
        /// Obtem um processo
        /// </summary>
        [HttpGet]
        [Route("processo/{ProcessoID:Int}")]
        [Permissao("permissao", "juridico-visualizar-processos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Processos" })]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseResult<Model.Processo> ObterProcesso([FromRoute, RequeridoNonZero] int ProcessoID)
        {
            using var CN = APP.IniciarConexaoDeLote();
            var Processo = APP.ObterProcesso(ProcessoID);
            if (Processo is null)
            {
                return ResponseNotFound<Model.Processo>("Processo não localizado.");
            }

            if (!APP.ConfirmarPropriedade(Processo, Sessao.Cliente.RegistroID, "Processo"))
            {
                return ResponseNotFound<Model.Processo>("Processo não localizado.", false);
            }

            return ResponseOk(new Model.Processo(Processo, APP.ObterOperadoresSource()));
        }

        /// <summary>
        /// Obtem uma lista resumida de processos
        /// </summary>
        [HttpGet]
        [Route("processos")]
        [Permissao("permissao", "juridico-listar-processos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Processos" })]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseArrayResult<Model.ProcessoDeListagem[]> ListarProcessos()
        {
            using var CN = APP.IniciarConexaoDeLote();
            var Processo = APP.ObterProcessosDeListagem(Sessao.Cliente.RegistroID);
            return ResponseArray(Processo.Select(x => new Model.ProcessoDeListagem(x, APP.ObterOperadoresSource(), APP)).ToArray());
        }

        /// <summary>
        /// Atualiza um processo
        /// </summary>
        [HttpPut]
        [Route("processo/{ProcessoID:Int}")]
        [Permissao("permissao", "juridico-editar-processos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Processos" })]
        [ResponseCodes(200, 400, 401, 403, 500)]
        public ResponseResult<Model.Processo> AtualizarProcesso([FromRoute, RequeridoNonZero] int ProcessoID, ParamModel.Processo ProcessoParams)
        {
            using var BDCn = APP.IniciarConexaoDeLote();

            var Processo = APP.ObterProcesso(ProcessoID);
            if (Processo is null)
            {
                return ResponseNotFound<Model.Processo>("Processo não localizado.");
            }

            if (!APP.ConfirmarPropriedade(Processo, Sessao.Cliente.RegistroID, "Processo"))
            {
                return ResponseNotFound<Model.Processo>("Processo não localizado.", false);
            }


            List<string> Erros = new();
            if (ProcessoParams.Partes.SafeCount() < 2)
            {
                Erros.Add("O parâmetro Partes deve conter 2 ou mais partes");
            }


            if (APP.ChecarProcessoExistePeloNumero(Processo.Numero, Sessao.Cliente.RegistroID, ProcessoID))
            {
                return ResponseErro<Model.Processo>(new UIERPWStatusException(400, $"Já existem um processo cadastrado com o número {Processo.Numero.Replace(" ", "")}."));
            }

            if (Erros.Count > 0)
            {
                return ResponseBadRequest<Model.Processo>(new ValidacaoErrorsException(Erros.ToArray()));
            }

            var Ret = APP.AtualizarProcesso(Processo, ProcessoParams.ObterDTO());
            if (!Ret)
            {
                return ResponseException<Model.Processo>(Ret.Exception);
            }

            return ResponseOk(new Model.Processo(Ret.Retorno, APP.ObterOperadoresSource(), APP));
        }

        /// <summary>
        /// Gera relatório em Pdf
        /// </summary>
        [HttpGet]
        [Route("processos/relatorio")]
        [Permissao("permissao", "juridico-listar-processos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Processos" })]
        [ResponseCodes(200, 400, 401, 403, 500)]
        public async Task<IActionResult> GerarRelatorio([FromQuery] ParamModel.ParametrosDeRelatorioJuridico Params)
        {
            using var CN = APP.IniciarConexaoDeLote();
            var FileRet = await APP.GerarRelatorioDeProcessos(Sessao.Cliente.RegistroID, Params);
            if (!FileRet.Sucesso)
            {
                Log.Error(FileRet.Exception, "Não foi possível gerar o PDF de relatório processos");
                return ResponseException<IResponseModel>(new ERPException("Falha gerando o relatório.", FileRet.Exception));
            }

            HttpContext.Response.Headers.Add("Cache-Control", "max-age=120");
            return this.File(FileRet.Retorno, MimeTypeMap.GetFileNameMimeType("file.pdf"), "Relatório De Processos.pdf");
        }

        #endregion

        #region "Natureza Jurídica"

        /// <summary>
        /// Obtem uma coleção de naturezas jurídica cadastradas
        /// </summary>
        [HttpGet]
        [Route("naturezasjurica")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Naturezas Jurídica" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseArrayResult<Model.NaturezaJuridica[]> ObterNaturezasJuridica()
        {
            var Ret = APP.ObterNaturezasJuridicasDoCliente(Sessao.Cliente.RegistroID);
            return ResponseArray(Ret.Select(x => new Model.NaturezaJuridica(x)).ToArray());
        }


        /// <summary>
        /// cadastra uma natureza jurídica
        /// </summary>
        [HttpPost]
        [Route("naturezajurica")]
        [Permissao("permissao", "juridico-gerenciar-naturezas")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Naturezas Jurídica" })]
        [ResponseCodes(201, 400, 401, 403, 500)]
        public ResponseResult<Model.NaturezaJuridica> AdicionarNaturezasJuridicas(ParamModel.NaturezaJuridica Params)
#pragma warning restore CS1591
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, 0);

            var Ret = APP.SalvarNaturezaJuridica(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.NaturezaJuridica>(Ret.Exception);
            }

            return ResponseCreated(new Model.NaturezaJuridica(DTO));
        }

        /// <summary>
        /// Altera uma natureza jurídica
        /// </summary>
        [HttpPut]
        [Route("naturezajurica/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-naturezas")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Naturezas Jurídica" })]
        [ResponseCodes(200, 400, 403, 404, 500)]
        public ResponseResult<Model.NaturezaJuridica> AlterarNaturezasJuridicas([FromRoute, RequeridoNonZero] int id, ParamModel.NaturezaJuridica Params)
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, id);

            var Ret = APP.SalvarNaturezaJuridica(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.NaturezaJuridica>(Ret.Exception);
            }

            return ResponseOk(new Model.NaturezaJuridica(DTO));
        }


        /// <summary>
        /// Exclui uma natureza jurídica
        /// </summary>
        [HttpDelete]
        [Route("naturezajurica/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-naturezas")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Naturezas Jurídica" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.NaturezaJuridica> ExcluirNaturezasJuridicas([FromRoute, RequeridoNonZero] int id)
        {
            var Ret = APP.ExcluirNaturezaJuridica(id, Sessao.Cliente.RegistroID);
            if (!Ret.Sucesso)
            {
                return ResponseErro<Model.NaturezaJuridica>(Ret.Exception);
            }

            return ResponseOk(new Model.NaturezaJuridica(Ret.Retorno));
        }

        #endregion

        #region "Unidade"

        /// <summary>
        /// Obtem uma coleção de unidades
        /// </summary>
        [HttpGet]
        [Route("unidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Unidades" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseArrayResult<Model.Unidade[]> ObterUnidades()
        {
            var Ret = APP.ObterUnidadesDoCliente(Sessao.Cliente.RegistroID);
            return ResponseArray(Ret.Select(x => new Model.Unidade(x)).ToArray());
        }


        /// <summary>
        /// cadastra uma unidade
        /// </summary>
        [HttpPost]
        [Route("unidade")]
        [Permissao("permissao", "juridico-gerenciar-unidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Unidades" })]
        [ResponseCodes(201, 401, 403, 500)]
        public ResponseResult<Model.Unidade> AdicionarUnidade(ParamModel.Unidade Params)
#pragma warning restore CS1591
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, 0);

            var Ret = APP.SalvarUnidade(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Unidade>(Ret.Exception);
            }

            return ResponseCreated(new Model.Unidade(DTO));
        }

        /// <summary>
        /// Altera uma unidade
        /// </summary>
        [HttpPut]
        [Route("unidade/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-unidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Unidades" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Unidade> AlterarNaturezasJuridicas([FromRoute, RequeridoNonZero] int id, ParamModel.Unidade Params)
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, id);

            var Ret = APP.SalvarUnidade(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Unidade>(Ret.Exception);
            }

            return ResponseOk(new Model.Unidade(DTO));
        }


        /// <summary>
        /// Exclui uma unidade
        /// </summary>
        [HttpDelete]
        [Route("unidade/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-unidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Unidades" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Unidade> ExcluirUnidade([FromRoute, RequeridoNonZero] int id)
        {
            var Ret = APP.ExcluirUnidade(id, Sessao.Cliente.RegistroID);
            if (!Ret.Sucesso)
            {
                return ResponseErro<Model.Unidade>(Ret.Exception);
            }

            return ResponseOk(new Model.Unidade(Ret.Retorno));
        }

        #endregion

        #region "Probabilidades"

        /// <summary>
        /// Obtem uma coleção de probabilidades
        /// </summary>
        [HttpGet]
        [Route("probabilidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Probabilidades" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseArrayResult<Model.Probabilidade[]> ObterProbabilidades()
        {
            var Ret = APP.ObterProbabilidadesDoCliente(Sessao.Cliente.RegistroID);
            return ResponseArray(Ret.Select(x => new Model.Probabilidade(x)).ToArray());
        }


        /// <summary>
        /// cadastra uma probabilidade
        /// </summary>
        [HttpPost]
        [Route("probabilidade")]
        [Permissao("permissao", "juridico-gerenciar-propabilidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Probabilidades" })]
        [ResponseCodes(201, 401, 403, 404, 500)]
        public ResponseResult<Model.Probabilidade> AdicionarProbabilidade(ParamModel.Probabilidade Params)
#pragma warning restore CS1591
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, 0);

            var Ret = APP.SalvarProbabilidade(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Probabilidade>(Ret.Exception);
            }

            return ResponseCreated(new Model.Probabilidade(DTO));
        }

        /// <summary>
        /// Altera uma probabilidade
        /// </summary>
        [HttpPut]
        [Route("probabilidade/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-propabilidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Probabilidades" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Probabilidade> AlterarNaturezasJuridicas([FromRoute, RequeridoNonZero] int id, ParamModel.Probabilidade Params)
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, id);

            var Ret = APP.SalvarProbabilidade(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Probabilidade>(Ret.Exception);
            }

            return ResponseOk(new Model.Probabilidade(DTO));
        }


        /// <summary>
        /// Exclui uma probabilidade
        /// </summary>
        [HttpDelete]
        [Route("probabilidade/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-propabilidades")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Probabilidades" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Probabilidade> ExcluirProbabilidade([FromRoute, RequeridoNonZero] int id)
        {
            var Ret = APP.ExcluirProbabilidade(id, Sessao.Cliente.RegistroID);
            if (!Ret.Sucesso)
            {
                return ResponseErro<Model.Probabilidade>(Ret.Exception);
            }

            return ResponseOk(new Model.Probabilidade(Ret.Retorno));
        }

        #endregion

        #region "Status"

        /// <summary>
        /// Obtem uma coleção de Status
        /// </summary>
        [HttpGet]
        [Route("Status")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Status" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseArrayResult<Model.Status[]> ObterStatus()
        {
            var Ret = APP.ObterStatusDoCliente(Sessao.Cliente.RegistroID);
            return ResponseArray(Ret.Select(x => new Model.Status(x)).ToArray());
        }


        /// <summary>
        /// cadastra um Status
        /// </summary>
        [HttpPost]
        [Route("Status")]
        [Permissao("permissao", "juridico-gerenciar-status")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Status" })]
        [ResponseCodes(201, 401, 403, 404, 500)]
        public ResponseResult<Model.Status> AdicionarStatus(ParamModel.Status Params)
#pragma warning restore CS1591
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, 0);

            var Ret = APP.SalvarStatus(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Status>(Ret.Exception);
            }

            return ResponseCreated(new Model.Status(DTO));
        }

        /// <summary>
        /// Altera um status
        /// </summary>
        [HttpPut]
        [Route("Status/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-status")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Status" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Status> AlterarStatus([FromRoute, RequeridoNonZero] int id, ParamModel.Status Params)
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, id);

            var Ret = APP.SalvarStatus(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Status>(Ret.Exception);
            }

            return ResponseOk(new Model.Status(DTO));
        }


        /// <summary>
        /// Exclui um status
        /// </summary>
        [HttpDelete]
        [Route("Status/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-status")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Status" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Status> ExcluirStatus([FromRoute, RequeridoNonZero] int id)
        {
            var Ret = APP.ExcluirStatus(id, Sessao.Cliente.RegistroID);
            if (!Ret.Sucesso)
            {
                return ResponseErro<Model.Status>(Ret.Exception);
            }

            return ResponseOk(new Model.Status(Ret.Retorno));
        }

        #endregion

        #region "Resultados"

        /// <summary>
        /// Obtem uma coleção de resultados processuais
        /// </summary>
        [HttpGet]
        [Route("resultadosprocessuais")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Resultados Processuais" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseArrayResult<Model.ResultadoProcessual[]> ObterResultados()
        {
            var Ret = APP.ObterResultadosProcessuaisDoCliente(Sessao.Cliente.RegistroID);
            return ResponseArray(Ret.Select(x => new Model.ResultadoProcessual(x)).ToArray());
        }


        /// <summary>
        /// cadastra um resultado processual
        /// </summary>
        [HttpPost]
        [Route("resultadoprocessual")]
        [Permissao("permissao", "juridico-gerenciar-resultados")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Resultados Processuais" })]
        [ResponseCodes(201, 401, 403, 404, 500)]
        public ResponseResult<Model.ResultadoProcessual> AdicionarResultado(ParamModel.ResultadoProcessual Params)
#pragma warning restore CS1591
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, 0);

            var Ret = APP.SalvarResultadoProcessual(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.ResultadoProcessual>(Ret.Exception);
            }

            return ResponseCreated(new Model.ResultadoProcessual(DTO));
        }

        /// <summary>
        /// Altera um resultado processual
        /// </summary>
        [HttpPut]
        [Route("resultadoprocessual/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-resultados")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Resultados Processuais" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.ResultadoProcessual> AlterarResultado([FromRoute, RequeridoNonZero] int id, ParamModel.ResultadoProcessual Params)
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, id);

            var Ret = APP.SalvarResultadoProcessual(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.ResultadoProcessual>(Ret.Exception);
            }

            return ResponseOk(new Model.ResultadoProcessual(DTO));
        }


        /// <summary>
        /// Exclui um resultado processual
        /// </summary>
        [HttpDelete]
        [Route("resultadoprocessual/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-resultados")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Resultados Processuais" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.ResultadoProcessual> ExcluirResultadoProcessual([FromRoute, RequeridoNonZero] int id)
        {
            var Ret = APP.ExcluirResultadoProcessual(id, Sessao.Cliente.RegistroID);
            if (!Ret.Sucesso)
            {
                return ResponseErro<Model.ResultadoProcessual>(Ret.Exception);
            }

            return ResponseOk(new Model.ResultadoProcessual(Ret.Retorno));
        }

        #endregion

        #region Arquivos

        /// <summary>
        /// Obtem o tamanho utilizado por arquivos no sistema.
        /// </summary>
        [HttpGet]
        [Route("espacoinfo")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Arquivos" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseResult<Model.EspacoEmDisco> ObterEspacoUtilizado()
        {
            return ResponseOk(new Model.EspacoEmDisco(APP.ObterEspacoUtilizado(Sessao.Cliente.RegistroID)));
        }


        /// <summary>
        /// Efetua o upload de um arquivo
        /// </summary>
        [HttpPost]
        [Route("arquivo")]
        [Permissao("permissao", "juridico-anexar-arquivos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Arquivos" })]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseResult<Model.UploadStatus> Upload([Required] IFormFile Arquivo)
        {
            var Ret = APP.SalvarArquivo(Sessao.Cliente.RegistroID, Arquivo, Sessao.Operador.RegistroID, true);

            if (!Ret)
            {
                if (Ret.Exception is ERPException ERPEx)
                {
                    switch (ERPEx.ErrorCode)
                    {
                        case ErrorCodes.LIMITE_STORAGE_ATINGIDO:
                        {
                            return ResponseException<Model.UploadStatus>(Ret.Exception, 403);
                        }
                    }
                }

                return ResponseException<Model.UploadStatus>(Ret.Exception, 500);
            }

            return ResponseOk(new Model.UploadStatus(Ret.Retorno));
        }


        /// <summary>
        /// Efetua o upload de um arquivo para um processo
        /// </summary>
        [HttpPost]
        [Route("processo/{ProcessoID:int}/arquivo")]
        [Permissao("permissao", "juridico-anexar-arquivos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Processos", "Jurídico - Arquivos" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.UploadStatus> UploadParaProcesso([Required] int ProcessoID, [Required] IFormFile Arquivo)
        {
            var Processo = APP.ObterProcessoRef(ProcessoID);

            if (Processo is null)
            {
                return this.ResponseNotFound<Model.UploadStatus>("Processo não localizado");
            }

            if (!APP.ConfirmarPropriedade(Processo, Sessao.Cliente.RegistroID, "Processo"))
            {
                return ResponseNotFound<Model.UploadStatus>("Processo não localizado.", false);
            }

            var Ret = APP.SalvarArquivo(Processo, Arquivo, Sessao.Operador.RegistroID);
            if (!Ret)
            {
                if (Ret.Exception is ERPException ERPEx)
                {
                    switch (ERPEx.ErrorCode)
                    {
                        case ErrorCodes.LIMITE_STORAGE_ATINGIDO:
                        {
                            return ResponseException<Model.UploadStatus>(Ret.Exception, 403);
                        }
                    }
                }

                return ResponseException<Model.UploadStatus>(Ret.Exception, 500);
            }

            return ResponseOk(new Model.UploadStatus(Ret.Retorno));
        }

        /// <summary>
        /// exclui um arquivo
        /// </summary>
        [HttpDelete]
        [Route("arquivo/{ArquivoID:int}")]
        [Permissao("permissao", "juridico-excluir-arquivos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Arquivos" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<APIOk> DeleteArquivo([FromRoute] int ArquivoID)
        {
            var Ret = APP.ExcluirArquivo(Sessao.Cliente.RegistroID, ArquivoID, Sessao.Operador);

            if (!Ret)
            {
                if (Ret.Exception is ERPException ERPEx)
                {
                    switch (ERPEx.ErrorCode)
                    {
                        case ErrorCodes.LIMITE_STORAGE_ATINGIDO:
                        {
                            return ResponseException<APIOk>(Ret.Exception, 403);
                        }
                    }
                }

                return ResponseException<APIOk>(Ret.Exception, 500);
            }

            return ResponseAPIOk();
        }


        /// <summary>
        /// download de um arquivo jurídico
        /// </summary>
        [HttpGet]
        [Route("download/{ArquivoID:int}")]
        [Permissao("permissao", "juridico-baixar-arquivos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Arquivos" })]
        public Task<IActionResult> DownloadArquivo([FromRoute] int ArquivoID)
        {
            using var BDCn = APP.IniciarConexaoDeLote();

            var Arquivo = APP.ObterArquivo(ArquivoID);
            if (Arquivo is null)
            {
                Log.Error("Arquivo não localizado com o ID " + ArquivoID);
                this.HttpContext.Response.StatusCode = 404;
                return Task.FromResult<IActionResult>(ResponseNotFound<IResponseModel>("Arquivo não localizado."));
            }

            var ProcRef = APP.ObterProcessoRefPeloArquivo(Arquivo.RegistroID);
            if (ProcRef is null)
            {
                Log.Error("O Arquivo ID " + ArquivoID + " não possui nenhum processo embendado.");
                this.HttpContext.Response.StatusCode = 404;
                return Task.FromResult<IActionResult>(ResponseNotFound<IResponseModel>("Arquivo não localidado."));
            }

            if (!APP.ConfirmarPropriedade(ProcRef, Sessao.Cliente.RegistroID, "Processo"))
            {
                return Task.FromResult<IActionResult>(ResponseNotFound<IResponseModel>("Arquivo não localizado."));
            }

            var File = APP.ObterArquivoDoStorage(Arquivo);
            if (File is null)
            {
                Log.Error("Arquivo ID " + ArquivoID + " não localizado com em nenhum storage");
                return Task.FromResult<IActionResult>(ResponseNotFound<IResponseModel>("Arquivo não localizado."));
            }

            return Task.FromResult<IActionResult>(this.File(File.Dados, MimeTypeMap.GetFileNameMimeType(Arquivo.Nome), Arquivo.Nome));
        }

        #endregion

        #region "Acesso"

        /// <summary>
        /// Obtem licenciamento de operadores
        /// </summary>
        [HttpGet]
        [Route("licenciamento")]
        [Permissao("permissao", "juridico-admin")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Acesso" }, Description = "Faz alguma coisa")]
        [ResponseCodes(200, 401, 403, 500)]
        public ResponseResult<Model.LicenciamentoOperadores> ObterLicencas()
        {
            return ResponseOk(new Model.LicenciamentoOperadores(APP.ObterLicenciamentoDeOperadores(Sessao.Cliente.RegistroID)));
        }

        #endregion

        #region "Tipo"

        /// <summary>
        /// Obtem uma coleção de Tipo
        /// </summary>
        [HttpGet]
        [Route("Tipos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Tipo" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseArrayResult<Model.Tipo[]> ObterTipos()
        {
            var Ret = APP.ObterTiposProcDoCliente(Sessao.Cliente.RegistroID);
            return ResponseArray(Ret.Select(x => new Model.Tipo(x)).ToArray());
        }


        /// <summary>
        /// cadastra um Tipo
        /// </summary>
        [HttpPost]
        [Route("Tipo")]
        [Permissao("permissao", "juridico-gerenciar-tipos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Tipo" })]
        [ResponseCodes(201, 401, 403, 404, 500)]
        public ResponseResult<Model.Tipo> AdicionarTipo(ParamModel.Tipo Params)
#pragma warning restore CS1591
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, 0);

            var Ret = APP.SalvarTipoProc(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Tipo>(Ret.Exception);
            }

            return ResponseCreated(new Model.Tipo(DTO));
        }

        /// <summary>
        /// Altera um Tipo
        /// </summary>
        [HttpPut]
        [Route("Tipo/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-tipos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Tipo" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Tipo> AlterarTipo([FromRoute, RequeridoNonZero] int id, ParamModel.Tipo Params)
        {
            var DTO = Params.ToDTO(Sessao.Cliente.RegistroID, id);

            var Ret = APP.SalvarTipoProc(DTO);
            if (!Ret.IsOk)
            {
                return ResponseErro<Model.Tipo>(Ret.Exception);
            }

            return ResponseOk(new Model.Tipo(DTO));
        }


        /// <summary>
        /// Exclui um Tipo
        /// </summary>
        [HttpDelete]
        [Route("Tipo/{id:int}")]
        [Permissao("permissao", "juridico-gerenciar-tipos")]
        [SwaggerOperation(Tags = new[] { "Jurídico - Tipo" })]
        [ResponseCodes(200, 401, 403, 404, 500)]
        public ResponseResult<Model.Tipo> ExcluirTipo([FromRoute, RequeridoNonZero] int id)
        {
            var Ret = APP.ExcluirTipo(id, Sessao.Cliente.RegistroID);
            if (!Ret.Sucesso)
            {
                return ResponseErro<Model.Tipo>(Ret.Exception);
            }

            return ResponseOk(new Model.Tipo(Ret.Retorno));
        }

        #endregion
    }


}
