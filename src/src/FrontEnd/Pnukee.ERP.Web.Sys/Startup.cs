
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualBasic;
using Pnukee.ERP.Web.Sys.Code.Inicializacao;
using Pnukee.ERP.Web.Sys.Code.Middlewares;
using Pnukee.ERP.Web.Sys.Code.SRHubs;
using Pnukee.ERP.Web.Sys.Dev.Recall.Code;

namespace Pnukee.ERP.Web.Sys
{
    public class Startup : Startuper
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base("Pnukee ERP", configuration, env)
        {

        }
        protected override void PreConfigureServices(IServiceCollection Services)
        {

            ModuloGlobal.SetGlobalLog(Log);
            Services.AddHttpContextAccessor();
            Services.UseSessao(Log);

            Services.AddMiniProfiler(options =>
            {
                options.RouteBasePath = "/profiler";
                options.ColorScheme = StackExchange.Profiling.ColorScheme.Dark;
            });

        }

        protected override void PreConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            app.MapWhen(ctx => ctx.Request.Path.ToString().ToLowerInvariant().EndsWith("logoff"),
                AppBuilder =>
                {
                    AppBuilder.UseMiddleware<LogoffMiddleware>();
                });

            app.MapWhen(ctx => ctx.Request.Path.ToString().ToLowerInvariant().EndsWith("avatar.jpg"),
                AppBuilder =>
                {
                    AppBuilder.UseAvatarGen();
                });

            app.UseWhen(ctx => ctx.Request.Path.ToString().ToLowerInvariant().EndsWith("/assets/scripts/virtual/frontconfigs.js"),
                AppBuilder =>
                {
                    AppBuilder.UseMiddleware<JSFrontConfigsMiddleware>();
                });

            app.MapWhen(ctx => ctx.Request.Path.ToString().ToLowerInvariant().EndsWith("/ping"),
                AppBuilder =>
                {
                    AppBuilder.Run(async (context) =>
                    {
                        await context.Response.WriteAsync("Pong @" + DateAndTime.Now);
                    });
                });

            app.UseMiniProfiler();


        }
        protected override void PostConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {


            if (string.IsNullOrWhiteSpace(env.WebRootPath))
            {
                env.WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "assets");
            }

            app.UseEndpoints(Endpoints =>
            {
                Endpoints.MapHub<GlobalHub>("/srpipe");
            });



        }

        protected override void PostConfigureServices(IServiceCollection Services)
        {
            Services.AddSignalR(Opts =>
            {
                Opts.EnableDetailedErrors = Enviroment.IsDevelopment();
            });

            Services.AddBundleTable(this.Log, this.Configuration, (c) =>
            {
                c.Versionar = !this.Enviroment.IsDevelopment();
                c.UseBundle = false; //!this.Enviroment.IsDevelopment();
                c.UseCDN = false; //!this.Enviroment.IsDevelopment();
            });

            Services.AddMenuCache(this.Log);

        }
        protected override Assembly[] ObterModulosAssemblyes(string ModulosPrefixPath, string ModulosCompilationPath)
        {
            if (!ModulosPrefixPath.EndsWith("\\"))
            {
                ModulosPrefixPath += "\\";
            }

            if (!ModulosCompilationPath.StartsWith("\\"))
            {
                ModulosCompilationPath = "\\" + ModulosCompilationPath;
            }

            if (!ModulosCompilationPath.EndsWith("\\"))
            {
                ModulosCompilationPath += "\\";
            }

            var ModuloJuridico = AssemblyLoadContext.Default.LoadFromAssemblyPath(this.ConstruirModuloPath(ModulosPrefixPath, ModulosCompilationPath, "Automec - Juridico", "Pnukee.ERP.Web.Modulos.Automec.Juridico.dll"));
            var ModuloRecall = AssemblyLoadContext.Default.LoadFromAssemblyPath(this.ConstruirModuloPath(ModulosPrefixPath, ModulosCompilationPath, "Recall", "Pnukee.ERP.Web.Modulos.Recall.dll"));

            // return new[] { ModuloJuridico, ModuloRecall };
            return new[] { ModuloJuridico };
        }

        private string ConstruirModuloPath(string ModulosPrefixPath, string ModulosCompilationPath, string ModuloFolder, string DLLFileName)
        {
            var Ret = $@"{ModulosPrefixPath}\{ModuloFolder}\{ModulosCompilationPath}{DLLFileName}";
            Ret = Ret.Replace(@"\\", @"\");

            Log.Information("Carregando Módulo do caminho {Ret}", Ret);
            return Ret;


        }
    }

}
