using System.Reflection;
using Microsoft.Extensions.FileProviders;
using Pnukee.ERP.API.Inicializacao;
using Pnukee.ERP.API.Privada.Auth;
using Pnukee.ERP.API.Security;
using Pnukee.ERP.BackgroundServices.Notificacoes;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Interfaces.Modulos;

namespace Pnukee.ERP.API.Privada
{
    public class Startup : Startuper
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base("Pnukee ERP - API Privada",
            configuration, env)
        {
            this.SwaggerSetupInfo = new SwaggerSetupInfo(
                this.AppNome,
                1,
                "docs",
                new SwaggerSetupInfoEndPoint(
                    "/swagger/v1/swagger.json",
                    "Versão 1"), "/assets/scripts/swagger-ui.js");
        }

        #region Overrides of Startuper

        protected override TokenParser ObterAutenticadorDeTokenDeAPI(IServiceProvider Services)
        {
            return new Autenticacao(Services.GetService<ISistema>());
        }

        protected override bool EhAplicacaoPrivada()
        {
            return true;
        }
        protected override void PreConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(env.ContentRootPath, "Assets")),
                RequestPath = "/Assets"
            });
        }

        protected override void PostConfigureServices(IServiceCollection Services)
        {

            //Notificacao Service
            Services.AddHostedService(Svcs => new NotificacaoService(Svcs.GetService<ISistema>()));

        }

        protected override Assembly[] ObterModulosAssemblyes(string ModulosPath)
        {
            try
            {


                if (!ModulosPath.EndsWith("\\"))
                {
                    ModulosPath += "\\";
                }

                Log.Information("Carregando Módulos de {ModulosPath}", ModulosPath);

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
                    Log.Warning("Não from encontrados assemblies de módulos no caminho {ModulosPath}", ModulosPath);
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
                            Log.Information("Carregado o módulo {AssemblyItem}", AssemblyItem.GetName());
                            Assemblyes.Add(AssemblyItem);
                        }
                    }
                    catch
                    {

                        Log.Warning("Não foi possível carregar a assembly " + Dll);

                    }

                }

                return Assemblyes.ToArray();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        #endregion
    }
}