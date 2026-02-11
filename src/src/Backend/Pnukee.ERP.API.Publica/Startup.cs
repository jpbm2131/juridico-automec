using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Pnukee.ERP.API.Inicializacao;
using Pnukee.ERP.API.Middlewares;
using Pnukee.ERP.API.Publica.Auth;
using Pnukee.ERP.API.Security;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Interfaces.Modulos;

namespace Pnukee.ERP.API.Publica
{
    public class Startup : Startuper
    {

        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base("Pnukee ERP - API", configuration, env)
        {
            this.SwaggerSetupInfo = new SwaggerSetupInfo(
                this.AppNome,
                1,
                "docs",
                new SwaggerSetupInfoEndPoint(
                    "/swagger/v1/swagger.json",
                    "Versão 1"),
                "/assets/scripts/swagger-ui.js");
        }

        protected override TokenParser ObterAutenticadorDeTokenDeAPI(IServiceProvider Services)
        {
            return new Autenticacao(Services.GetService<ISistema>());
        }
        protected override void PreConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCors("CorsPollicy");

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(env.ContentRootPath, "Assets")),
                RequestPath = "/Assets"
            });

            app.UseMiddleware<NoCorsMiddleware>();
        }
        protected override void PostConfigureServices(IServiceCollection Services)
        {
            Services.AddCors(o => o.AddPolicy("CorsPollicy", builder =>
            {
                builder.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
            }));

        }

        protected override bool EhAplicacaoPrivada()
        {
            return false;
        }

        protected override void PreConfigureServices(IServiceCollection Services)
        {



        }

        protected override Assembly[] ObterModulosAssemblyes(string ModulosPath)
        {
            if (!ModulosPath.EndsWith("\\"))
            {
                ModulosPath += "\\";
            }

            var DirInfo = new DirectoryInfo(ModulosPath);
            var Files = DirInfo.GetFiles();
            if (Files.Length == 0)
            {
                return Array.Empty<Assembly>();
            }

            var PnkFiles = Files.Where(x =>
                x.Name.StartsWith("Pnukee.ERP.", StringComparison.OrdinalIgnoreCase) &&
                x.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) &&
                !x.Name.EndsWith(".interfaces.dll", StringComparison.OrdinalIgnoreCase)).ToArray();

            if (PnkFiles.Length == 0)
            {
                Log.AddVar("Modulos Path", ModulosPath).Warning("Não foram encontrados modulos no caminho");
                return Array.Empty<Assembly>();
            }


            var Assemblyes = new List<Assembly>();


            foreach (var Dll in PnkFiles)
            {
                try
                {

                    var AssemblyItem = Assembly.LoadFrom(Dll.FullName);

                    var hasType = AssemblyItem.GetTypes().Any(x => x.IsAssignableTo(typeof(IModuloERP)));
                    if (hasType)
                    {
                        Log.AddVar("Modulo Path", Dll.FullName).Verbose("Encontrado Módulo " + Dll.Name);
                        Assemblyes.Add(AssemblyItem);
                    }
                } catch
                {

                    Log.Warning("Não foi possível carregar a assembly " + Dll);

                }

            }

            if (Assemblyes.Count == 0)
            {
                Log.AddVar("Modulos Path", ModulosPath).Warning("Não foram encontrados modulos no caminho");
                return Array.Empty<Assembly>();
            } else
            {
                Log.ToInformation($"Encontrados {Assemblyes.Count():Modulos} de módulos");
            }

            return Assemblyes.ToArray();
        }
    }
}