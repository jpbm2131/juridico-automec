namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ERPBadRequestException : ERPWStatusException
    {
        public ERPBadRequestException(string Message, bool IgnorarRegistro = false) : base(400, Message, IgnorarRegistro)
        {
        }

        public ERPBadRequestException(string Message, Exception innerException, bool IgnorarRegistro = false) : base(400, Message, innerException, IgnorarRegistro)
        {
        }
    }
}
