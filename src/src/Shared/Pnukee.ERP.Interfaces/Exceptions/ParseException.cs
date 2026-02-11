namespace Pnukee.ERP.Interfaces.Exceptions
{
    public class ParseException : ERPException
    {


        public ParseException(string Message, string ParseData, bool IgnorarRegistro = false) : base(Message, IgnorarRegistro)
        {
            this.ParseData = ParseData;
        }

        public ParseException(string Message, string ParseData, Exception innerException, bool IgnorarRegistro = false) : base(Message, innerException, IgnorarRegistro)
        {
            this.ParseData = ParseData;
        }

        public string ParseData { get; }
    }
}
