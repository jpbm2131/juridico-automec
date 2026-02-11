using Pnukee.ERP.Core.Contatantes;

namespace Pnukee.ERP.Core.Responses
{
    public class ExceptionResponseModel : IResponseModel
    {
        public ExceptionResponseModel(Exception Erro, string UIMessage, int ErroCode, string TraceID) : this(Erro, TraceID, ErroCode)
        {
            this.uiMessage = UIMessage;
            this.error = Erro.Message;
        }

        public ExceptionResponseModel(Exception Erro, string TraceID, int ErroCode)
        {
            this.error = Erro.Message;
            this.traceId = TraceID;
            this.innerEx = Erro.InnerException != null;
            this.ErroCode = (ErroCode > 0) ? ErroCode : ErrorCodes.ERRO_GERAL;
        }

        public string error { get; }
        public string traceId { get; }
        public bool innerEx { get; }
        public string uiMessage { get; }
        public int ErroCode { get; set; }
    }
}