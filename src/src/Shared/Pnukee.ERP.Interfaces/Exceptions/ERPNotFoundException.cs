namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ERPNotFoundException : ERPWStatusException
    {
        public ERPNotFoundException(string Message, bool IgnorarRegistro = true) : base(404, Message, IgnorarRegistro)
        {
        }

        public ERPNotFoundException(string Message, Exception innerException, bool IgnorarRegistro = true) : base(404, Message, innerException, IgnorarRegistro)
        {
        }
    }
}
