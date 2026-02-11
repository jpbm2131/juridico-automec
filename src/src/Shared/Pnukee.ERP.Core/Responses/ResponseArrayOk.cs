using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Core.Responses;

public class ResponseArrayOk<T> : ResponseArrayResult<T> where T : IEnumerable<IResponseModel>
{
    protected ResponseArrayOk(IHttpContextProvider ContextProvider, int StatusCode, T data) : base(ContextProvider, StatusCode, data)
    {
    }

    public ResponseArrayOk(IHttpContextProvider ContextProvider, T data) : base(ContextProvider, 200, data)
    {
    }
}