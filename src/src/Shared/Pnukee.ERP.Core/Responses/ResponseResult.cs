using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Core.Responses
{
    public abstract class ResponseResult<T> : ResponseResultBase where T : IResponseModel
    {

        private readonly T _Data;

        //public T data { get; }

        protected override object GetData()
        {
            return this._Data;
        }


        protected ResponseResult(IHttpContextProvider ContextProvider, int StatusCode, Exception Ex) : base(ContextProvider, StatusCode, Ex)
        {
        }

        protected ResponseResult(IHttpContextProvider ContextProvider, int StatusCode, T data) : base(ContextProvider, StatusCode)
        {
            _Data = data;
        }
    }
}