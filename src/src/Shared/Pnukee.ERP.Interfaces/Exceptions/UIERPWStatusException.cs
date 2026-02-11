namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class UIERPWStatusException : UIERPException, IHttpException
    {

        public UIERPWStatusException(int Status, string Message, bool IgnorarRegistro = false) : base(Message, Message, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }
        public UIERPWStatusException(int Status, string Message, string UIMensagem, bool IgnorarRegistro = false) : base(Message, UIMensagem, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }

        public UIERPWStatusException(int Status, string Message, string UIMensagem, Exception innerException, bool IgnorarRegistro = false) : base(Message, UIMensagem, innerException, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }




        public UIERPWStatusException(int Status, string Message, string UIMensagem, int ErrorCode, bool IgnorarRegistro = false) : base(Message, UIMensagem, ErrorCode, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }

        public UIERPWStatusException(int Status, string Message, string UIMensagem, Exception innerException, int ErrorCode, bool IgnorarRegistro = false) : base(Message, UIMensagem, innerException, ErrorCode, IgnorarRegistro)
        {
            this.HttpStatus = Status;
        }

        public int HttpStatus { get; }


    }
}
