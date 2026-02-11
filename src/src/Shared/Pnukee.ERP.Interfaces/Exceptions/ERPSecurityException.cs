namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ERPSecurityException : ERPException
    {
        private readonly string _ExtraData;
        public string ExtraData { get; }

        public ERPSecurityException(string Message, string ExtraData) : base(Message, false)
        {
            this.ExtraData = ExtraData;
        }

        public ERPSecurityException(string Message, string ExtraData, Exception innerException) : base(Message, innerException, false)
        {
            _ExtraData = ExtraData;
        }
    }
}
