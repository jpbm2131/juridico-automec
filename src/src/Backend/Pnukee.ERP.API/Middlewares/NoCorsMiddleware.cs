using Microsoft.AspNetCore.Http;

namespace Pnukee.ERP.API.Middlewares
{
    public class NoCorsMiddleware
    {
        private readonly RequestDelegate _next;

        public NoCorsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {

            context.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
            context.Response.Headers.Add("Access-Control-Allow-Methods", "GET,HEAD,OPTIONS,POST,PUT,PATCH,DELETE");
            context.Response.Headers.Add("Access-Control-Allow-Headers", "*");
            context.Response.Headers.Add("No-Cors", "True");


            if (!context.Request.Headers.Origin.Any())
            {
                context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
            } else
            {
                context.Response.Headers.Add("Access-Control-Allow-Origin", context.Request.Headers.Origin.ToString());
            }


            if (!context.Request.Method.Equals("options", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            context.Response.StatusCode = 204;
        }

    }
}
