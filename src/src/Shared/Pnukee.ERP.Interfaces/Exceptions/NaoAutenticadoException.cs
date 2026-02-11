namespace Pnukee.ERP.Interfaces.Exceptions;

public class NaoAutenticadoException : ERPException
{
    public NaoAutenticadoException(string message) : base(message)
    {
    }

    public NaoAutenticadoException(string message, Exception innerException) : base(message, innerException)
    {
    }
}