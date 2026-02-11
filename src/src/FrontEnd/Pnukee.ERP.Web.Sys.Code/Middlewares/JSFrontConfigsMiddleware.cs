using System.Text;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;

namespace Pnukee.ERP.Web.Sys.Code.Middlewares
{
    public class JSFrontConfigsMiddleware
    {
        private readonly RequestDelegate _Next;

        public JSFrontConfigsMiddleware(RequestDelegate next)
        {
            _Next = next;
        }

        public Task Invoke(HttpContext context, ISessao Sessao, Sistema.Sistema Sistema)
        {

            //window.FrontConfigs={APPNome:'Pnukee ERP',APIUrl:'https://api.pnkerp.local',Sessao: null,sck: 'Sessao',}

            var Configs = new FrontConfigs()
            {
                APPNome = Sistema.AppNome,
                APIUrl = Sistema.Configs.APIPublicaUrlBase.ToString(),
                sck = ERPPageAuth.SESSAO_COOKIE_NAME
            };

            if (Sessao is not null && !((Sessao)Sessao).Invalida)
            {
                Configs.Sessao = new FrontConfigsSessao()
                {
                    PipeToken = Uri.EscapeDataString(SessaoPipe.CriarToken(Sessao, Sistema.Configs.PrivateToken)),
                    Token = Sessao.Token,
                    Operador = new ObjetoNomeIndex()
                    {
                        Nome = Sessao.Operador.Nome,
                        RegistroID = Sessao.Operador.RegistroID
                    }
                };

                if (Sessao.Cliente is not null)
                {
                    Configs.Sessao.Cliente = new ObjetoNomeIndex()
                    {
                        Nome = Sessao.Cliente.Nome,
                        RegistroID = Sessao.Cliente.RegistroID
                    };
                }

            }

            context.Response.Headers.Add("content-type", "text/javascript");

            var SB = new StringBuilder();
            SB.Append("window.FrontConfigs = ");
            SB.Append(JsonConvert.SerializeObject(Configs));



            context.Response.WriteAsync(SB.ToString());

            return Task.CompletedTask;
        }

        private class FrontConfigs
        {
            public string APPNome { get; set; }
            public string APIUrl { get; set; }
            public FrontConfigsSessao Sessao { get; set; }
            public string sck { get; set; }

        }

        private class FrontConfigsSessao
        {
            public ObjetoNomeIndex Operador { get; set; }
            public ObjetoNomeIndex Cliente { get; set; }
            public string Token { get; set; }
            public string PipeToken { get; set; }

        }


    }
}
