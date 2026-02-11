using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Pages
{
    public abstract class ERPPageAuth : ERPPage
    {
        public const string SESSAO_COOKIE_NAME = "Sessao";

        private bool _IgnoreSync;
        private bool _Mocked;

        protected ERPPageAuth(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs) : base(Sistema, Bundlers, JSConfigs)
        {
            var S = Sessao as Sessao;
            if (S is null)
            {
                return;
            }

            if (!S.Invalida)
            {
                this.Sessao = S;
            }

        }

        protected abstract bool ConfirmarAcessoPermitido();



        public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {

            if (_IgnoreSync)
            {
                return;
            }

            this.Log.Verbose("Iniciando a execução da página");
            _IgnoreSync = true;

            if (this.Sessao != null)
            {
                if (this.ConfirmarAcessoPermitido())
                {

                    this.FrontConfigs.Token = this.Sessao.Token;
                    this.Log.Verbose("Iniciando processamento da página");
                    this.OnSessaoReady(context);
                    base.OnPageHandlerExecuting(context);
                } else
                {
                    this.Log.Error("Acesso não permitido - Perfil inferior ao perfil requerido");
                    context.HttpContext.Response.Redirect("/", false);
                    context.HttpContext.Response.CompleteAsync();
                }
            } else
            {
                this.Log.Error("Não Autenticado");
                Response.Redirect("/auth/login", false);
            }

        }
        protected virtual void PreExecuteComSessao(PageHandlerExecutingContext context)
        {

        }
        protected virtual void OnSessaoReady(PageHandlerExecutingContext context)
        {

        }

        public Sessao Sessao { get; private set; }

        public override Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {

            this.OnPageHandlerExecuting(context);

            if (this.Sessao != null)
            {
                return base.OnPageHandlerExecutionAsync(context, next);
            } else
            {
                return Task.CompletedTask;
            }


        }

        protected void MockRequest()
        {
#if DEBUG
            _Mocked = true;
#endif
        }
        public RetornoDeOperacao<T> ObterAPIItem<T>(string EndPoint, int Versao, params JsonConverter[] JsonConverters) where T : class
        {
            Sistema.Rest.API.Mock = _Mocked;

            var RetRest = Sistema.Rest.API.Get(EndPoint, Versao, Sessao.Token);

            if (!RetRest.Sucesso)
            {
                return RetRest.To<T>();
            }


            return ParseAPIData<T>(RetRest.Retorno, JsonConverters);
        }

        public RetornoDeOperacao<T> ParseAPIData<T>(string StrData, params JsonConverter[] JsonConverters) where T : class
        {
            try
            {
                if (StrData.IsNullOrEmpty())
                {
                    return new RetornoDeOperacao<T>(new ParseException("A resposta rest não possui dados tão pouco um padrão de api Pnukee ERP", StrData, false));
                }

                var J = JToken.Parse(StrData);

                if (J.Type != JTokenType.Object || J["data"] is null)
                {
                    return new RetornoDeOperacao<T>(new ParseException("A resposta rest não possui um padrão de api Pnukee ERP", StrData, false));
                }

                var Ret = JsonConvert.DeserializeObject<T>(J["data"].ToString(), JsonConverters ?? Array.Empty<JsonConverter>());
                return new RetornoDeOperacao<T>(Ret);
            } catch (Exception e)
            {
                return new RetornoDeOperacao<T>(new ParseException("Ocorreu um erro efetuando o parse do resultado. Examine a inner exception para mais detalhes", StrData, e, true));
            }
        }
    }
}

