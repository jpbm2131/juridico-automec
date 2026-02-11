using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Core.Responses;

public class ResponseOk<T> : ResponseResult<T> where T : IResponseModel
{
    protected ResponseOk(IHttpContextProvider ContextProvider, int StatusCode, T data) : base(ContextProvider, StatusCode, data)
    {
    }

    public ResponseOk(IHttpContextProvider ContextProvider, T data) : base(ContextProvider, 200, data)
    {
    }

}