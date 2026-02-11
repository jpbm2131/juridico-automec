using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Globals.Kernel;
using ILogger = Serilog.ILogger;

namespace Pnukee.ERP.Web.Sys.Code.Inicializacao
{
    public abstract class Startuper
    {
        //private Type[] _AplicacoesTipos;
        private Assembly[] _ModulosAssemblyes;

#if DEBUG
        private bool _DebugMode = true;
#else
      private bool _DebugMode = false;
#endif
        protected Startuper(string APPNome, IConfiguration configuration, IWebHostEnvironment env)
        {
            this.AppNome = APPNome;
            this.Configuration = configuration;

            if (env.IsDevelopment())
            {
                this.Log.Warning("Operando o sistema em Develpment Mode");
            }

            this.Enviroment = env;
        }

        public IWebHostEnvironment Enviroment { get; set; }


        public ILogger Log => Serilog.Log.Logger;
        public string AppNome { get; }
        public IConfiguration Configuration { get; }

        public Assembly[] ObterModulos()
        {
            if (_ModulosAssemblyes is null)
            {
                throw new InvalidOperationException("Não é possível carregar os modulos antes da chamada de carga");
            }

            return _ModulosAssemblyes;

        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            this.Log.Debug("Configurando Services...");

            this.PreConfigureServices(services);
            this.OnConfigureServices(services);
            this.PostConfigureServices(services);

            this.Log.Information("Services Configurados!");
        }

        protected virtual void PostConfigureServices(IServiceCollection Services)
        {
        }

        protected virtual void OnConfigureServices(IServiceCollection Services)
        {
            Services.UsePathProvider();


            Services.AddConexoes(this.Log, this.Configuration, this.AppNome);
            Services.AddSistema(Log, this.Configuration, this.AppNome);

            //if (true)
            //{
            //    var ModulosPrefixPath = Configuration.GetSection("Modulos:PrefixPath").Value;
            //    var ModulosCompilationPath = Configuration.GetSection("Modulos:CompilePath").Value;

            //    var libraryPath = $"{ModulosPrefixPath}Clientes{ModulosCompilationPath}Pnukee.ERP.Web.Modulos.Clientes.dll";

            //}

            _ModulosAssemblyes = this.ObterModulosAssemblyes(
                Configuration.GetSection("Modulos:PrefixPath").Value,
                Configuration.GetSection("Modulos:CompilePath").Value
            );
            Services.Configure<MvcRazorRuntimeCompilationOptions>(options =>
            {

                var ModulosPrefixPath = Configuration.GetSection("Modulos:PrefixPath").Value;
                var ModulosCompilationPath = Configuration.GetSection("Modulos:CompilePath").Value;

                var libraryPath = $"{ModulosPrefixPath}";
                options.FileProviders.Add(new PhysicalFileProvider(libraryPath));



            });
            Services.AddRazorPages(options =>
            {

                if (Enviroment.IsDevelopment() || _DebugMode)
                {
                    options.RootDirectory = "/";

                    Log.Warning("Adicionando Models da pasta DEV");
                    options.Conventions.AddFolderRouteModelConvention("/", model =>
                    {

                        if (model.RelativePath.StartsWith("/dev/", StringComparison.OrdinalIgnoreCase))
                        {
                            return;
                        }
                        var selectorCount = model.Selectors.Count;
                        for (var i = 0; i < selectorCount; i++)
                        {
                            var selector = model.Selectors[i];
                            model.Selectors.Add(new SelectorModel
                            {
                                AttributeRouteModel = new AttributeRouteModel
                                {
                                    Order = 2,
                                    Template = selector.AttributeRouteModel.Template.Substring(5)
                                }
                            });
                        }
                    });
                }
            }).AddRazorRuntimeCompilation();



            var MVC = Services.AddMvc()
                 .AddJsonOptions(options =>
                 {
                     options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                 });

            _ModulosAssemblyes.ForIn(x =>
            {
                MVC.AddApplicationPart(x);
            });



            Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

            Services.AddRouting(options => options.LowercaseUrls = true);
            Services.AddFrontConfigs(this.Log, this.Configuration, this.AppNome);
        }

        private IFileProvider[] RegistrarModulosStaticFiles(IWebHostEnvironment Env, Assembly[] Assemblyes)
        {


            IFileProvider FileProvider;
            var Ret = new List<IFileProvider>();
            foreach (Assembly A in Assemblyes)
            {
                // create a "web root" file provider for the embedded static files
                // found on wwwroot folder
                FileProvider = new ManifestEmbeddedFileProvider(A, "assets");

                // register a new composite provider containing
                // the old web root file provider
                // and the new one we just created
                //Env.WebRootFileProvider = new CompositeFileProvider
                //    (Env.WebRootFileProvider, FileProvider);
                Ret.Add(FileProvider);
            }

            return Ret.ToArray();
        }

        private Type[] CarregarTiposDeAplicacoesDoAssembly(Assembly Assembly)
        {
            return Assembly.GetTypes().Where(x =>
            {

                if (x.IsInterface) return false;
                if (x.IsAbstract) return false;

                return x.IsAssignableTo(typeof(IModuloAPP));

            }).ToArray();

        }
        protected virtual Assembly[] ObterModulosAssemblyes(string ModuloPrefixPath, string ModuloCompilationPath)
        {
            return null;
        }
        protected virtual void PreConfigureServices(IServiceCollection Services)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.Log.Debug("Configurando Middlewares...");

            this.PreConfigure(app, env);
            this.OnConfigure(app, env);
            this.PostConfigure(app, env);

            this.Log.Information("Middlewares Configurados!");
        }


        protected virtual void OnConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseProcessTimeHeader();

            if (env.IsDevelopment() || _DebugMode)
            {
                Log.Warning("Rodando em Debug Mode");
                app.UseDeveloperExceptionPage();
            }

            var ProvPluginsFileProviders = RegistrarModulosStaticFiles(this.Enviroment, _ModulosAssemblyes).ToList();
            var MainRootFileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "assets"));
            Log.AddVar("Path", env.ContentRootPath).Information("Associando Path de Assets");
            ProvPluginsFileProviders.Add(MainRootFileProvider);

#if DEBUG
            var DevRootFileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "dev"));
            ProvPluginsFileProviders.Add(DevRootFileProvider);
#endif

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new CompositeFileProvider(ProvPluginsFileProviders),
                RequestPath = "/assets"
            });

            this.ConfigurarCultura(app, env);

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapRazorPages();


            });



        }



        private void ConfigurarCultura(IApplicationBuilder app, IWebHostEnvironment env)
        {

            Log.Debug("Configurando a Cultura da Aplicação");

            var Culture = new CultureInfo("pt-BR");

            CultureInfo.DefaultThreadCurrentCulture = Culture;
            CultureInfo.DefaultThreadCurrentUICulture = Culture;

            Thread.CurrentThread.CurrentCulture = Culture;
            Thread.CurrentThread.CurrentUICulture = Culture;

            app.UseRequestLocalization(new RequestLocalizationOptions()
            {
                DefaultRequestCulture = new RequestCulture(new CultureInfo("pt-BR")),
                SupportedCultures = new List<CultureInfo>
                {
                    new CultureInfo("pt-BR")
                },
                SupportedUICultures = new List<CultureInfo>
                {
                    new CultureInfo("pt-BR")
                },
            });

        }

        protected virtual void PostConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {
        }

        protected virtual void PreConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {
        }
    }
}