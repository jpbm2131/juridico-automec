using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Core.Responses
{
    public class ResponseCreated<T> : ResponseOk<T> where T : IResponseModel
    {
        public ResponseCreated(IHttpContextProvider ContextProvider, T data) : base(ContextProvider, 201, data)
        {
        }
    }
}