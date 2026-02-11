using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;
using Serilog;

namespace Pnukee.ERP.Web.Pages
{
    public abstract class ERPPage : RawPage, IUrlAssetsMapper
    {

        protected ERPPage(Sistema.Sistema Sistema, BundleTable Bundlers, IFrontConfigs JSConfigs) : base(Bundlers, JSConfigs)
        {
            this.LogContext = Sistema.IniciarLogger("Pages." + this.GetType().Name.Replace("Page", "").Replace("Model", ""));
            this.Log = LogContext.CriarLogger();
            this.Sistema = Sistema;

        }

        public ILoggerManager LogContext { get; set; }

        public override void OnPageHandlerExecuted(PageHandlerExecutedContext context)
        {

            this.ViewData["title"] = ObterTitulo();
            base.OnPageHandlerExecuted(context);
        }

        private string ObterTitulo()
        {

            var Attrs = this.GetType().GetCustomAttributes(false);
            if (Attrs.OfType<PageTitle>().SafeCount() == 0)
            {
                return Sistema.AppNome;
            }

            return Attrs.OfType<PageTitle>().First().Titulo;

        }

        protected ILogger Log { get; }

        protected Sistema.Sistema Sistema { get; }

        public string MapHelp(string HelpEndPoint)
        {
            if (!HelpEndPoint.StartsWith("/"))
            {
                HelpEndPoint = "/" + HelpEndPoint;
            }


            var HelpHost = Sistema.Configs.HelpHost.ToString();
            if (HelpHost.IsNullOrEmpty())
            {
                return HelpEndPoint;
            }

            if (HelpHost.EndsWith("/"))
            {
                HelpHost = HelpHost.InverseRemove(0, 1);
            }

            return HelpHost + HelpEndPoint;
        }

        public string MapAsset(string AssetEndPoint)
        {
            if (!AssetEndPoint.StartsWith("/"))
            {
                AssetEndPoint = "/" + AssetEndPoint;
            }


            var CDN = Sistema.Configs.CDNBase.ToString();
            if (CDN.IsNullOrEmpty() || Sistema.Configs.IgnorarCDN)
            {
                return AssetEndPoint;
            }

            if (CDN.EndsWith("/"))
            {
                CDN = CDN.InverseRemove(0, 1);
            }


            return CDN + AssetEndPoint;

        }

        public RetornoDeOperacao<T> ObterPrivItem<T>(string EndPoint, int Versao) where T : class
        {
            return ObterPrivItem<T>(EndPoint, Versao, null);
        }
        public RetornoDeOperacao<T> ObterPrivItem<T>(string EndPoint, int Versao, params JsonConverter[] JsonConverters) where T : class
        {

            var RetRest = Sistema.Rest.Priv.Get(EndPoint, Versao);
            if (!RetRest.Sucesso)
            {
                if (RetRest.Exception is RequestException && RetRest.Exception.InnerException is not null)
                {
                    return new RetornoDeOperacao<T>(RetRest.Exception.InnerException);
                }
                return RetRest.To<T>();
            }

            try
            {
                if (RetRest.Retorno.IsNullOrEmpty())
                {
                    return new RetornoDeOperacao<T>(new ParseException("A resposta rest não possui dados tão pouco um padrão de api Pnukee ERP", RetRest.Retorno, false));
                }

                var J = JToken.Parse(RetRest.Retorno);

                if (J.Type != JTokenType.Object || J["data"] is null)
                {
                    return new RetornoDeOperacao<T>(new ParseException("A resposta rest não possui um padrão de api Pnukee ERP", RetRest.Retorno, false));
                }

                var Ret = JsonConvert.DeserializeObject<T>(J["data"].ToString(), JsonConverters ?? Array.Empty<JsonConverter>());
                return new RetornoDeOperacao<T>(Ret);


            } catch (Exception e)
            {
                return new RetornoDeOperacao<T>(new ParseException("Ocorreu um erro efetuando o parse do resultado. Examine a inner exception para mais detalhes", RetRest.Retorno, e, true));
            }

        }


    }
}
