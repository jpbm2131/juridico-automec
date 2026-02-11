using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.Core.BackEnd.Controllers
{
    [ApiController]
    public class APIControllerBase : ControllerBase, IHttpContextProvider
    {
        public APIControllerBase(ILogger Logger)
        {
            this.Log = Logger;
        }

        protected ILogger Log { get; }

        #region Implementation of IHttpContextProvider

        [NonAction]
        public void SetStatus(int StatusCode)
        {
            this.Response.StatusCode = StatusCode;
        }

        #endregion

        protected ResponseArrayOk<T> ResponseArray<T>(T ArrayData) where T : IEnumerable<IResponseModel>
        {
            return new ResponseArrayOk<T>(this, ArrayData);
        }

        protected ResponseOk<T> ResponseOk<T>(T Data) where T : IResponseModel
        {
            return new ResponseOk<T>(this, Data);
        }

        protected ResponseOk<T> ResponseCreated<T>(T Data) where T : IResponseModel
        {
            return new ResponseCreated<T>(this, Data);
        }
        protected ResponseException<T> ResponseException<T>(Exception Exception, string Mensagem, bool IgnorarRegistro = false) where T : IResponseModel
        {
            Log.ToError(Exception, $"{Mensagem}");
            if (Exception is IHttpException Ex)
            {
                return new ResponseException<T>(new ERPException(Mensagem, Exception), Ex.HttpStatus, ErrorCodes.ERRO_GERAL, this, IgnorarRegistro);
            } else
            {
                return new ResponseException<T>(new ERPException(Mensagem, Exception), 500, ErrorCodes.ERRO_GERAL, this, IgnorarRegistro);
            }

        }
        protected ResponseException<T> ResponseException<T>(Exception Exception, bool IgnorarRegistro = false) where T : IResponseModel
        {
            Log.ToError(Exception);
            if (Exception is IHttpException Ex)
            {
                return new ResponseException<T>(Exception, Ex.HttpStatus, ErrorCodes.ERRO_GERAL, this, IgnorarRegistro);
            } else if (Exception is ERPException EEx)
            {
                return new ResponseException<T>(Exception, 500, EEx.ErrorCode, this, IgnorarRegistro);
            } else
            {
                return new ResponseException<T>(new ERPException("Ocorreu um erro processando a operação. Detalhes podem ser obtidos nos registros de erro.", Exception), 500, ErrorCodes.ERRO_GERAL, this, IgnorarRegistro);
            }

        }
        protected ResponseException<T> ResponseException<T>(Exception Exception, int StatusCode, bool IgnorarRegistro = false) where T : IResponseModel
        {
            Log.ToError(Exception);

            if (Exception is ERPException EEx)
            {
                return new ResponseException<T>(Exception, StatusCode, EEx.ErrorCode, this, IgnorarRegistro);
            } else
            {
                return new ResponseException<T>(new ERPException("Ocorreu um erro processando a operação. Detalhes podem ser obtidos nos registros de erro.", Exception), StatusCode, ErrorCodes.ERRO_GERAL, this, IgnorarRegistro);
            }

        }


        protected ResponseException<T> ResponseBadRequest<T>(Exception Exception, bool IgnorarRegistro = false) where T : IResponseModel
        {
            return ResponseException<T>(Exception, 400, IgnorarRegistro);
        }
        protected ResponseException<T> ResponseNotFound<T>(string Mensagem = "Objeto não localizado", bool IgnorarRegistro = true) where T : IResponseModel
        {
            return ResponseException<T>(new ERPWStatusException(404, Mensagem, IgnorarRegistro), IgnorarRegistro);
        }



        protected ResponseException<T> ResponseProibido<T>(string Motivo, bool IgnorarRegistro = false) where T : IResponseModel
        {
            return ResponseException<T>(new OperacaoProibidaException(Motivo), 403, IgnorarRegistro);
        }

        protected ResponseException<T> ResponseProibido<T>(Exception Exception, bool IgnorarRegistro = false) where T : IResponseModel
        {
            return ResponseException<T>(Exception, 403, IgnorarRegistro);
        }

        protected ResponseException<T> ResponseErro<T>(Exception Exception, string Mensagem = null, bool IgnorarRegistro = false) where T : IResponseModel
        {
            var StatusE = Exception as IHttpException;
            var UIEx = Exception as IUIException;
            var IgnorarRegEx = Exception as IExceptionRegistroController;
            var CodigoEx = Exception as ERPException;

            if (Mensagem.IsNullOrEmpty())
            {
                Mensagem = (UIEx is not null) ? UIEx.UIMensagem : Exception.Message;
            }

            var CodigoErro = ErrorCodes.ERRO_GERAL;
            if (CodigoEx is not null)
            {
                CodigoErro = (CodigoEx.ErrorCode != 0) ? CodigoEx.ErrorCode : ErrorCodes.ERRO_GERAL;
            }

            IgnorarRegistro = (IgnorarRegEx is not null) ? IgnorarRegEx.IgnorarRegistro || IgnorarRegistro : IgnorarRegistro;

            return ResponseException<T>(new ERPException(Mensagem, Exception, CodigoErro), StatusE?.HttpStatus ?? 500, IgnorarRegistro);
        }

        protected ResponseOk<APIOk> ResponseAPIOk()
        {
            return ResponseOk<APIOk>(new APIOk());
        }
    }
}