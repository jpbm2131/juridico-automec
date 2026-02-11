namespace Pnukee.ERP.Interfaces.Exceptions;

public class OperacaoProibidaException : ERPException
{
    public OperacaoProibidaException(string message) : base(message)
    {
    }

    public OperacaoProibidaException(string message, Exception innerException) : base(message, innerException)
    {
    }
}