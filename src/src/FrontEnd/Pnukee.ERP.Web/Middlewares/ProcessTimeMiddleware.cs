using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Pnukee.ERP.Web.Middlewares
{
    public class ProcessTimeMiddleware
    {
        private readonly RequestDelegate _next;

        public ProcessTimeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var watch = new Stopwatch();
            watch.Start();

            context.Response.OnStarting(state =>
            {
                watch.Stop();
                var httpContext = (HttpContext)state;
                httpContext.Response.Headers.Add("X-Response-Time-Milliseconds", new[] { watch.ElapsedMilliseconds.ToString() });

                return Task.CompletedTask;
            }, context);

            await _next(context);
        }
    }
}
