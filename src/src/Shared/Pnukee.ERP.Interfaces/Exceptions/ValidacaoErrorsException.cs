using Newtonsoft.Json;

namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ValidacaoErrorsException : ERPException, IExceptionErrorObjectSource
    {
        public ValidacaoErrorsException(string[] Erros) : base(JsonConvert.SerializeObject(Erros))
        {
            this.ErroObject = Erros;
        }

        #region Implementation of IExceptionErrorObjectSource

        public object ErroObject { get; }

        #endregion
    }
}
