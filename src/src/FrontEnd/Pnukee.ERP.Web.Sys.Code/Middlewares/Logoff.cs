using Microsoft.AspNetCore.Http;
using Pnukee.ERP.Web.Models.Acesso;

namespace Pnukee.ERP.Web.Sys.Code.Middlewares
{
    public class LogoffMiddleware
    {
        private readonly RequestDelegate _Next;

        public LogoffMiddleware(RequestDelegate next)
        {
            _Next = next;
        }

        public Task Invoke(HttpContext context, ISessao Sessao, Sistema.Sistema Sistema)
        {
            if (Sessao is not null && !((Sessao)Sessao).Invalida)
            {
                Sistema.Services.Auth.Logoff(Sessao);
            }

            context.Response.Redirect("/auth/login");
            return Task.CompletedTask;
        }
    }
}
