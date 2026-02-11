namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class UIERPException : ERPException, IUIException
    {

        public UIERPException(string Mensagem, string UIMensagem, bool IgnorarRegistro = false) : this(Mensagem, UIMensagem, null, IgnorarRegistro)
        {
        }

        public UIERPException(string Messagem, string UIMensagem, Exception InnerException, bool IgnorarRegistro = false) : base(Messagem, InnerException, IgnorarRegistro)
        {
            this.UIMensagem = UIMensagem;
        }



        public UIERPException(string Message, string UIMensagem, int ErrorCode, bool IgnorarRegistro = false) : base(Message, ErrorCode, IgnorarRegistro)
        {
            this.UIMensagem = UIMensagem;
        }

        public UIERPException(string Message, string UIMensagem, Exception innerException, int ErrorCode, bool IgnorarRegistro = false) : base(Message, innerException, ErrorCode, IgnorarRegistro)
        {
            this.UIMensagem = UIMensagem;
        }

        public string UIMensagem { get; set; }

    }
}
