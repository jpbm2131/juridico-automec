using System.Collections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Core.Responses
{


    public abstract class ResponseResultBase : IActionResult
    {
        private readonly int _StatusCode;
        private readonly Exception _Ex;
        private readonly bool _EhException;

        public bool sucesso { get; }

        protected ResponseResultBase(IHttpContextProvider ContextProvider, int StatusCode, Exception Ex)
        {
            _EhException = true;
            _StatusCode = StatusCode;
            _Ex = Ex;
            this.sucesso = false;
            ContextProvider.SetStatus(StatusCode);
        }


        protected ResponseResultBase(IHttpContextProvider ContextProvider, int StatusCode)
        {
            _EhException = false;
            _StatusCode = StatusCode;
            this.sucesso = true;
            ContextProvider.SetStatus(StatusCode);
        }


        #region Implementation of IActionResult
        protected abstract object GetData();

        public async Task ExecuteResultAsync(ActionContext context)
        {

            var Opts = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            var Export = JObject.Parse(JsonConvert.SerializeObject(this, Opts));

            Export.Remove("DefaultPath");



            if (_EhException)
            {

                if (_Ex is IExceptionErrorObjectSource)
                {
                    var _ExObj = JObject.Parse(JsonConvert.SerializeObject(_Ex));
                    Export["erro"] = _ExObj["ErroObject"];
                }

                Export.Add("status", new JValue(this._StatusCode));
            } else
            {
                Export.Remove("erro");

                if (this.GetData() is IEnumerable DataObj)
                {
                    Export.Add("data", JArray.Parse(JsonConvert.SerializeObject(DataObj, Opts)));
                } else
                {
                    Export.Add("data", JObject.Parse(JsonConvert.SerializeObject(this.GetData(), Opts)));
                }


            }


            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var executor = context.HttpContext.RequestServices.GetRequiredService<IActionResultExecutor<ContentResult>>();

            var ContentResult = new ContentResult()
            {
                Content = Export.ToString(),
                ContentType = "application/json",
                StatusCode = this._StatusCode
            };

            await executor.ExecuteAsync(context, ContentResult);
        }



        #endregion
    }
}
