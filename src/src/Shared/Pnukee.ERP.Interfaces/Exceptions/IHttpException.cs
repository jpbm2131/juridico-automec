namespace Pnukee.ERP.Interfaces.Exceptions;

public interface IHttpException
{
    public int HttpStatus { get; }
}