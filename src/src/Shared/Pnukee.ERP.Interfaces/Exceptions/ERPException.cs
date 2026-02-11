using System.Runtime.Serialization;

namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ERPException : Exception, IExceptionRegistroController
    {
        public int ErrorCode { get; }

        public ERPException()
        {
        }

        protected ERPException(SerializationInfo info, StreamingContext context, bool IgnorarRegistro = false) : base(info, context)
        {
            this.IgnorarRegistro = IgnorarRegistro;
        }

        public ERPException(string Message, bool IgnorarRegistro = false) : this(Message, null, IgnorarRegistro)
        {
        }

        public ERPException(string Message, Exception innerException, bool IgnorarRegistro = false) : base(Message, innerException)
        {
            this.IgnorarRegistro = IgnorarRegistro;
        }
        public ERPException(int ErrorCode)
        {
            this.ErrorCode = ErrorCode;
        }

        protected ERPException(SerializationInfo info, StreamingContext context, int ErrorCode, bool IgnorarRegistro = false) : base(info, context)
        {
            this.IgnorarRegistro = IgnorarRegistro;
            this.ErrorCode = ErrorCode;
        }

        public ERPException(string Message, int ErrorCode, bool IgnorarRegistro = false) : this(Message, null, IgnorarRegistro)
        {
            this.ErrorCode = ErrorCode;
        }

        public ERPException(string Message, Exception innerException, int ErrorCode, bool IgnorarRegistro = false) : base(Message, innerException)
        {
            this.IgnorarRegistro = IgnorarRegistro;
            this.ErrorCode = ErrorCode;
        }
        public bool IgnorarRegistro { get; }
    }
}
