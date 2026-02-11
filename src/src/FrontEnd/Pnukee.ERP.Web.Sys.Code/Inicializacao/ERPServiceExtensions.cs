using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.FrontEnd.Dados;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Middlewares;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Sys.Code.Pages;
using ILogger = Serilog.ILogger;
using SiteTokenAutenticador = Pnukee.ERP.Web.Sys.Code.Security.SiteTokenAutenticador;

namespace Pnukee.ERP.Web.Sys.Code.Inicializacao
{
    public static class ERPServiceExtensions
    {
        public static void AddBundleTable(this IServiceCollection services, ILogger Log, IConfiguration Configs, Action<BundleTableOptions> BundleTableOptions = null)
        {
            var Sistema = services.BuildServiceProvider().GetService<Sistema.Sistema>();

            if (Sistema is null)
            {
                throw new NullReferenceException("É necessário adicionar o sistema previamente caso se deseje utilizar CDN.");
            }

            services.AddSingleton((svc) =>
            {
                var ModulosBundles = CarregarJsonsDeBundles();

                var Options = new BundleTableOptions()
                {
                    UseBundle = true,
                    Versionar = true,
                    UseCDN = true
                };

                BundleTableOptions?.Invoke(Options);



                if (!Options.UseCDN)
                {
                    var BundleRet = new BundleTable(
                        Sistema.IniciarLogger(string.Empty).CriarLogger("BundleTables"),
                        Configs.GetValue<string>(WebHostDefaults.ContentRootKey), null,
                        true,
                        true,
                        ModulosBundles)
                    {
                        UseBundle = Options.UseBundle,
                        Versionar = false
                    };

                    Log.AddVar("Bundle", BundleRet).Information("Adicionando BundleTables");
                    return BundleRet;
                }



                var CDN = Sistema.Configs.IgnorarCDN ? null : Sistema.Configs.CDNBase.ToString();

                var BundleRet2 = new BundleTable(
                    Sistema.IniciarLogger(string.Empty).CriarLogger("BundleTables"),
                    Configs.GetValue<string>(WebHostDefaults.ContentRootKey),
                    CDN,
                    true,
                    true,
                    ModulosBundles)
                {
                    UseBundle = Options.UseBundle,
                    Versionar = false
                };

                Log.AddVar("Bundle", BundleRet2).Information("Adicionando BundleTables");
                return BundleRet2;
            });

        }
        private static string[] CarregarJsonsDeBundles()
        {

            var type = typeof(IBundleSource);

            var Assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var types = Assemblies.SelectMany(s => s.GetTypes());

            var Sources = types.Where(p => !p.IsInterface && p.IsAssignableTo(type));

            var Ret = new List<string>();

            foreach (var t in Sources)
            {
                var Source = Activator.CreateInstance(t) as IBundleSource;


                var JBundle = Source.ObterJsonBundle();
                var JA = JArray.Parse(JBundle);
                foreach (var J in JA)
                {
                    ((JObject)J).Add(new JProperty("source", Source.ObterResourcesNamespace()));
                    ((JObject)J).Add(new JProperty("assemblyName", Source.GetType().Assembly.FullName));
                }
                Ret.Add(JA.ToString());
            }

            return Ret.ToArray();

        }
        public static void AddConexoes(this IServiceCollection Services, ILogger Log, IConfiguration Configuration, string APPNome)
        {

            var ConexoesInfo = new ConexoesInfo
            {
                RedisConfigs = new RedisConfigs()
            };

            Configuration.GetSection("Conexoes:Redis").Bind(ConexoesInfo.RedisConfigs);
            Services.AddSingleton(ConexoesInfo);

        }
        public static void AddAutenticador(this IServiceCollection services)
        {
            services.AddTransient((svcs) => new SiteTokenAutenticador(svcs.GetService<Sistema.Sistema>()!));
        }

        public static void UseSessao(this IServiceCollection Services, ILogger Log)
        {
            Services.AddScoped((SvcProvider) =>
            {

                var HttpContext = SvcProvider.GetService<IHttpContextAccessor>() ?? throw new InvalidOperationException("Não foi possível obter o contexto da requisição.");
                var Sistema = SvcProvider.GetService<Sistema.Sistema>();

                if (HttpContext.HttpContext!.Request.Path.StartsWithSegments(new PathString("/srpipe")))
                {
                    if (!string.IsNullOrEmpty(HttpContext.HttpContext.Request.Query["s"]))
                    {

                        return new SessaoPipe(HttpContext.HttpContext.Request.Query["s"], Sistema!.Configs.PrivateToken);
                    }
                }
                var Autenticador = new SiteTokenAutenticador(Sistema);
                Autenticador.SetContext(HttpContext.HttpContext);
                var SecRet = Autenticador.Autenticar(false);
                return SecRet ?? Sessao.Vazia();
            });
        }
        public static void AddSistema(this IServiceCollection Services, ILogger Log, IConfiguration Configuration, string APPNome)
        {
            Services.AddSingleton(Svc =>
            {
                var Ret = new Sistema.Configs();
                Configuration.Bind("SistemaConfigs", Ret);
                return Ret;

            });
            Services.AddScoped(Svc =>
            {
                //var LF = Svc.GetService<ILoggerFactory>();
                var CNInfo = Svc.GetService<ConexoesInfo>();
                var Cfgs = Svc.GetService<Sistema.Configs>();

                if (CNInfo == null)
                {
                    throw new NullReferenceException("A Conexão Info deve ser configurada previamente ao sistema.");
                }


                return new Sistema.Sistema(APPNome, new LoggerManager(Log), CNInfo, Cfgs);

            });


        }

        public static void AddFrontConfigs(this IServiceCollection Services, ILogger Log, IConfiguration Configuration, string APPNome)
        {
            Services.AddSingleton<IFrontConfigs>(Svc =>
            {
                var APIUrl = Configuration.GetValue<string>("SistemaConfigs:APIPublicaUrlBase");
                return new JSConfigs(APPNome, APIUrl);
            });


        }
        public static void AddMenuCache(this IServiceCollection Services, ILogger Log)
        {
            Services.AddSingleton<IMenuCache>(Svc => new MenuCache());

        }

        public static IApplicationBuilder UseProcessTimeHeader(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ProcessTimeMiddleware>();
        }
        public class BundleTableOptions
        {
            public bool UseBundle { get; set; }
            public bool Versionar { get; set; }
            public bool UseCDN { get; set; }
        }
    }
}
