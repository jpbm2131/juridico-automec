namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ERPWStatusException : ERPException, IHttpException
    {

        public ERPWStatusException(int Status, int ErroCode, string Message, bool IgnorarRegistro = false) : base(Message, ErroCode, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }

        public ERPWStatusException(int Status, string Message, bool IgnorarRegistro = false) : base(Message, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }

        public ERPWStatusException(int Status, string Message, Exception innerException, bool IgnorarRegistro = false) : base(Message, innerException, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }

        #region Implementation of IHttpException

        public int HttpStatus { get; }

        #endregion
    }
}
