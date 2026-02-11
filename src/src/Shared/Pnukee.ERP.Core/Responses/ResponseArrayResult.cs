using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Core.Responses
{
    public abstract class ResponseArrayResult<T> : ResponseResultBase where T : IEnumerable<IResponseModel>
    {
        private IEnumerable<IResponseModel> _Data;

        protected override object GetData()
        {
            if (_Data is null) return null;
            return this._Data.ToArray();
        }


        protected ResponseArrayResult(IHttpContextProvider ContextProvider, int StatusCode, Exception Ex) : base(ContextProvider, StatusCode, Ex)
        {
        }

        protected ResponseArrayResult(IHttpContextProvider ContextProvider, int StatusCode, IEnumerable<IResponseModel> data) : base(ContextProvider, StatusCode)
        {
            _Data = data;
        }


    }

}
