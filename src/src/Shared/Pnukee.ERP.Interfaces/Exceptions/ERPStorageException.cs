using System.Runtime.Serialization;

namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ERPStorageException : ERPException
    {
        public ERPStorageException()
        {
        }

        protected ERPStorageException(SerializationInfo info, StreamingContext context, bool IgnorarRegistro = false) : base(info, context, IgnorarRegistro)
        {
        }

        public ERPStorageException(string Message, bool IgnorarRegistro = false) : base(Message, IgnorarRegistro)
        {
        }

        public ERPStorageException(string Message, Exception innerException, bool IgnorarRegistro = false) : base(Message, innerException, IgnorarRegistro)
        {
        }

        public ERPStorageException(int ErrorCode) : base(ErrorCode)
        {
        }

        protected ERPStorageException(SerializationInfo info, StreamingContext context, int ErrorCode, bool IgnorarRegistro = false) : base(info, context, ErrorCode, IgnorarRegistro)
        {
        }

        public ERPStorageException(string Message, int ErrorCode, bool IgnorarRegistro = false) : base(Message, ErrorCode, IgnorarRegistro)
        {
        }

        public ERPStorageException(string Message, Exception innerException, int ErrorCode, bool IgnorarRegistro = false) : base(Message, innerException, ErrorCode, IgnorarRegistro)
        {
        }

        public object Tag { get; init; }
    }
}
