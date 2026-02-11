using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Utils;
using Pnukee.ERP.Interfaces.Atributos;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;
using Swashbuckle.AspNetCore.Annotations;
using Model = Pnukee.ERP.ErpMec.Recall.Models.Response;
namespace Pnukee.ERP.ErpMec.Recall.Controllers
{
    public partial class RecallController
    {
        /// <summary>
        /// Obtem o tamanho utilizado por arquivos no sistema.
        /// </summary>
        [HttpGet]
        [Route("espacoinfo")]
        [SwaggerOperation(Tags = new[] { "Recall - Arquivos" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseResult<Model.EspacoEmDisco> ObterEspacoUtilizado()
        {
            return ResponseOk(new Model.EspacoEmDisco(APP.ObterEspacoUtilizado(Sessao.Cliente.RegistroID)));
        }


        /// <summary>
        /// Obtem um arquivo de Recall
        /// </summary>
        [HttpGet]
        [Route("recall/{RecallID:int}/arquivo/{ArquivoID:int}")]
        [SwaggerOperation(Tags = new[] { "Recall - Arquivos" })]
        [Permissao("permissao", "recall-baixar-arquivos")]
        [Produces("application/octet-stream")]
        public async Task<IActionResult> ObterArquivo([FromRoute, Requerido] int RecallID, [FromRoute, Requerido] int ArquivoID)
        {


            using var BDCn = APP.IniciarConexaoDeLote();

            var Arquivo = APP.ObterArquivo(ArquivoID);
            if (Arquivo is null)
            {
                Log.Error("Arquivo não localizado com o ID " + ArquivoID);
                this.HttpContext.Response.StatusCode = 404;
                return ResponseNotFound<IResponseModel>("Arquivo não localizado.");
            }

            if (!APP.ConfirmarPropriedade(Arquivo, Sessao.Cliente.RegistroID, "Arquivo"))
            {
                return new ResponseArrayException<Model.Arquivo[]>(new ERPWStatusException(404, "Recall não localizado", false), 404, this.HttpContext);
            }

            var File = await Task.Run(() => APP.ObterArquivoDoStorage(Arquivo));
            if (File is null)
            {
                Log.Error("Arquivo ID " + ArquivoID + " não localizado com em nenhum storage");
                return ResponseNotFound<IResponseModel>("Arquivo não localizado.");
            }

            HttpContext.Response.Headers.Add("Cache-Control", "max-age=31557600");
            HttpContext.Response.Headers.Add("Teste", "123");
            return this.File(File.Dados, MimeTypeMap.GetFileNameMimeType(Arquivo.Nome));

        }


        /// <summary>
        /// Obtem um arquivo com base no código de segurança.
        /// </summary>
        [HttpGet]
        [Route("arquivo/{Codigo}")]
        [SwaggerOperation(Tags = new[] { "Recall - Arquivos" })]
        [Produces("application/octet-stream")]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadArquivoPeloCodigo([FromRoute, Requerido] string Codigo)
        {
            var sArquivoID = Codigo.SomenteNumeros();
            if (sArquivoID.IsNullOrEmpty())
            {
                Log.Error("O código de arquivo não é um localizador válido.");
                this.HttpContext.Response.StatusCode = 404;
                return ResponseNotFound<IResponseModel>("Arquivo não localizado.");
            }

            var ArquivoID = Convert.ToInt32(sArquivoID);

            using var BDCn = APP.IniciarConexaoDeLote();

            var Arquivo = APP.ObterArquivo(ArquivoID);
            if (Arquivo is null)
            {
                Log.Error("Arquivo não localizado com o ID " + ArquivoID);
                this.HttpContext.Response.StatusCode = 404;
                return ResponseNotFound<IResponseModel>("Arquivo não localizado.");
            }

            if (!Arquivo.DownloadCode.Ou(string.Empty).Equals(Codigo, StringComparison.Ordinal))
            {
                Log.Error("O arquivo foi localizado, porém o código informado  " + Codigo + " não corresponde ao código do arquivo " + Arquivo.DownloadCode.Ou("[NENHUM]"));
                this.HttpContext.Response.StatusCode = 404;
                return ResponseNotFound<IResponseModel>("Arquivo não localizado.");
            }

            var File = await Task.Run(() => APP.ObterArquivoDoStorage(Arquivo));
            if (File is null)
            {
                Log.Error("Arquivo ID " + ArquivoID + " não localizado com em nenhum storage");
                return ResponseNotFound<IResponseModel>("Arquivo não localizado.");
            }

            HttpContext.Response.Headers.Add("Cache-Control", "max-age=31557600");
            HttpContext.Response.Headers.Add("Teste", "123");
            return this.File(File.Dados, MimeTypeMap.GetFileNameMimeType(Arquivo.Nome));

        }

        /// <summary>
        /// Efetua um upload de arquivo para o recall
        /// </summary>
        [HttpPost]
        [Route("arquivo")]
        [SwaggerOperation(Tags = new[] { "Recall - Arquivos" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseResult<Model.UploadStatusParaDownload> Upload([Required] IFormFile Arquivo, bool Privado = true)
        {
            var Ret = APP.SalvarArquivo(Sessao.Cliente.RegistroID, Arquivo, Sessao.Operador.RegistroID, true, Privado);

            if (!Ret)
            {
                if (Ret.Exception is ERPException ERPEx)
                {
                    switch (ERPEx.ErrorCode)
                    {
                        case ErrorCodes.LIMITE_STORAGE_ATINGIDO:
                        {
                            return ResponseException<Model.UploadStatusParaDownload>(Ret.Exception, 403);
                        }
                    }
                }

                return ResponseException<Model.UploadStatusParaDownload>(Ret.Exception, 500);
            }

            if (Privado)
            {
                return ResponseOk(Model.UploadStatus.ToUploadStatusParaDownload(Ret.Retorno));
            } else
            {
                var Host = this.HttpContext.Request.BaseUrl();
                if (Host.EndsWith("/"))
                {
                    Host = Host.InverseRemove(0);
                }

                Host += "/v1/recall/arquivo/";

                return ResponseOk(new Model.UploadStatusParaDownload(Ret.Retorno, Host));
            }


        }



        /// <summary>
        /// Efetua upload de um arquivo para o recall
        /// </summary>
        [HttpPost]
        [Route("recall/{RecallID:int}/arquivo")]
        [Permissao("permissao", "recall-permite-upload")]
        [SwaggerOperation(Tags = new[] { "Recall - Arquivos" }, Description = "Envia um arquivo para um recall.<br/>OS ARQUIVOS PASSADOS POR ESTE ENDPOINT SERÃO TRATADOS COMO PRIVADOS")]
        [ResponseCodes(200, 401, 404, 500)]
        public ResponseResult<Model.UploadStatus> UploadArquivo([FromRoute] int RecallID, [Required] IFormFile Arquivo)
        {


            var Recall = APP.ObterRecallIdent(RecallID);

            if (Recall is null)
            {
                return this.ResponseNotFound<Model.UploadStatus>("Recall não localizado");
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return ResponseNotFound<Model.UploadStatus>("Recall não localizado.", false);
            }

            var Ret = APP.SalvarArquivo(Recall, Arquivo, Sessao.Operador.RegistroID);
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
        /// Obtem os arquivos associados a um recall
        /// </summary>
        [HttpGet]
        [Route("recall/{RecallID:int}/arquivos")]
        [SwaggerOperation(Tags = new[] { "Recall - Arquivos" })]
        [ResponseCodes(200, 401, 500)]
        public ResponseArrayResult<Model.Arquivo[]> ListarArquivos([FromRoute] int RecallID)
        {

            var Recall = APP.ObterRecallIdent(RecallID);

            if (Recall is null)
            {
                return new ResponseArrayException<Model.Arquivo[]>(new ERPWStatusException(404, "Recall não localizado", false), 404, this.HttpContext);
            }

            if (!APP.ConfirmarPropriedade(Recall, Sessao.Cliente.RegistroID, "Recall"))
            {
                return new ResponseArrayException<Model.Arquivo[]>(new ERPWStatusException(404, "Recall não localizado", false), 404, this.HttpContext);
            }

            var Arquivos = APP.OterArquivosDoRecall(Recall);
            return ResponseArray(Arquivos.Select(x => new Model.Arquivo(x, APP.ObterOperadoresSource())).ToArray());
        }
    }
}
