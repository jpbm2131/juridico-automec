namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class LoginException : UIERPException, IHttpException
    {
        public LoginException(string Mensagem, string UIMensagem) : base(Mensagem, UIMensagem, true)
        {
            HttpStatus = 401;
        }

        public LoginException(string Messagem, string UIMensagem, Exception InnerException) : base(Messagem, UIMensagem, InnerException, true)
        {
        }

        #region Implementation of IHttpException

        public int HttpStatus { get; }

        #endregion
    }
}
