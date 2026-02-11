using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Microsoft.VisualBasic;
using Pnukee.ERP.API.Security;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Globals.Kernel;
using Pnukee.Framework.Net;
using Serilog;
using Serilog.AspNetCore;
using Serilog.Events;
using ILogger = Serilog.ILogger;

namespace Pnukee.ERP.API.Inicializacao
{
    public abstract class Startuper
    {
        private Type[] _AplicacoesTipos;
        public SwaggerSetupInfo SwaggerSetupInfo { get; set; }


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
            Services.AddHttpContextAccessor();
            Services.AddRazorPages();
            Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

            Services.AddControllers(opts =>
                {
                    opts.Conventions.Add(new ConstrollerConventionFilter(this.EhAplicacaoPrivada()));
                })
                .ConfigureApplicationPartManager(apm =>
                {
                    var Assemblyes = this.ObterModulosAssemblyes(
                        Configuration.GetSection("Modulos:Path").Value
                    );
                    if (Assemblyes.SafeCount() > 0)
                    {
                        var AppTypes = new List<Type>();
                        Assemblyes.ForIn(x =>
                        {
                            var Types = CarregarTiposDeAplicacoesDoAssembly(x);
                            if (Types.SafeCount() > 0)
                            {
                                AppTypes.AddRange(AppTypes);
                            }

                            apm.ApplicationParts.Add(new AssemblyPart(x));

                            _AplicacoesTipos = Types.ToArray();

                        });
                    }
                })
                .AddNewtonsoftJson();

            Services.AddAPIConfigs(Configuration);
            Services.AddConexoes(Log, Configuration, this.AppNome);
            Services.AddStorageProviders(Log, Configuration);
            Services.AddNotificadores(Log, Configuration);

            Services.AddSistema(Configuration, Log, this.AppNome, _AplicacoesTipos);


            if (this.SwaggerSetupInfo != null)
            {
                this.AddSwagger(Services);
            }

            var TokenParser = this.ObterAutenticadorDeTokenDeAPI(Services.BuildServiceProvider());
            if (TokenParser is not null)
            {
                Services.AddScoped<TokenParser>(this.ObterAutenticadorDeTokenDeAPI);
                Services.AddAuthorization();
                Services.AddAuthentication("Token").AddScheme<AuthenticationSchemeOptions, EndPointTokenAutenticador>("Token", null);
            }

            Services.AddMvc((Opts) =>
            {
                if (TokenParser is not null)
                {
                    var Policy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .AddAuthenticationSchemes("Token")
                        .Build();

                    Opts.Filters.Add(new AuthorizeFilter(Policy));
                }

            }).ConfigureApiBehaviorOptions(Opts =>
            {
                Opts.InvalidModelStateResponseFactory =
                    actionContext => new ResponseException<ExceptionResponseModel>(
                        ValidacaoErrorsFormater.Format(actionContext), 400, ErrorCodes.BAD_REQUEST, actionContext.HttpContext);

            }).AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });


            Services.AddRouting(options => options.LowercaseUrls = true);

        }

        protected abstract bool EhAplicacaoPrivada();

        private Type[] CarregarTiposDeAplicacoesDoAssembly(Assembly Assembly)
        {
            return Assembly.GetTypes().Where(x =>
            {

                if (x.IsInterface) return false;
                if (x.IsAbstract) return false;

                return x.IsAssignableTo(typeof(IModuloAPP));

            }).ToArray();

        }

        protected virtual Assembly[] ObterModulosAssemblyes(string ModuloPrefixPath)
        {
            return null;
        }

        protected abstract TokenParser ObterAutenticadorDeTokenDeAPI(IServiceProvider Services);


        protected virtual void AddSwagger(IServiceCollection Services)
        {
            var ModulosPathDirInfo = new DirectoryInfo(Configuration.GetSection("Modulos:Path").Value!);

            Services.AddSwaggerGen(Opts =>
            {
                Opts.SwaggerDoc(
                    "v" + this.SwaggerSetupInfo.Versao,
                    new OpenApiInfo
                    {
                        Title = this.AppNome,
                        Version = "V" + this.SwaggerSetupInfo.Versao
                    });

                Opts.AddSecurityDefinition("Token", new OpenApiSecurityScheme
                {
                    Description = "Autorização de sessão usando o Token Público",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Token"
                });
                Opts.EnableAnnotations();

                Opts.OperationFilter<SwaggerAuthFilter>();
                Opts.OperationFilter<SwaggerParamsFlter>();
                Opts.OperationFilter<SwaggerPermissoesFilter>();
                Opts.OperationFilter<SwaggerResponseModelFlter>();

                Opts.TagActionsBy(api =>
                {
                    if (api.GroupName != null)
                    {
                        return new[] { api.GroupName };
                    }

                    if (api.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
                    {
                        return new[] { controllerActionDescriptor.ControllerName };
                    }

                    throw new InvalidOperationException("Não foi possível determinar a tag para o endpoint.");
                });

                Opts.DocInclusionPredicate((name, api) => true);

                Opts.CustomSchemaIds(type => type.FullName);

                var xmlDocs = ModulosPathDirInfo.GetFiles("Pnukee.ERP.*.xml");

                Array.ForEach(xmlDocs, (d) =>
                {
                    Opts.IncludeXmlComments(d.FullName);
                });

            });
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

            app.UseSerilogRequestLogging(this.DefinirOptionsDeRequestLogging);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            if (this.SwaggerSetupInfo is not null)
            {
                this.UseSwagger(app, env);
            }

            this.ConfigurarCultura(app, env);

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            //app.UseCors();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapRazorPages();
            });

            app.MapWhen(ctx => ctx.Request.Path.ToString().ToLowerInvariant().EndsWith("/ping"),
                AppBuilder =>
                {
                    AppBuilder.Run(async (context) =>
                    {
                        await context.Response.WriteAsync("Pong @" + DateAndTime.Now);
                    });
                });
        }

        private void DefinirOptionsDeRequestLogging(RequestLoggingOptions Options)
        {

            var TemplateTag = "";
            var Template = "{TAG}HTTP {RequestMethod} {RequestPath} respondeu {StatusCode} em {Elapsed:0.0000} ms";


            Options.GetLevel = (httpContext, elapsed, ex) =>
            {
                if (ex is not null || httpContext.Response.StatusCode > 399)
                {
                    TemplateTag = "[ERROR] ";
                    return LogEventLevel.Error;
                }

                if (elapsed > 1000)
                {
                    TemplateTag = "[SLOW] ";
                    return LogEventLevel.Warning;
                }

                return LogEventLevel.Verbose;
            };

            Options.GetMessageTemplateProperties = (HttpContext, Path, elapsed, status) =>
            {
                return new[]
                {
                        new LogEventProperty("TAG", new ScalarValue(TemplateTag)),
                        new LogEventProperty("RequestMethod", new ScalarValue(HttpContext.Request.Method)),
                        new LogEventProperty("RequestPath", new ScalarValue(Path)),
                        new LogEventProperty("StatusCode", new ScalarValue(status)),
                        new LogEventProperty("Elapsed", new ScalarValue(elapsed)),
                };
            };

            Options.MessageTemplate = Template;

            Options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                var Claims = httpContext.User?.Claims;

                if (Claims.SafeCount() > 0)
                {
                    var Operador = Claims.FirstOrDefault(x => x.Type.Equals("Operador", StringComparison.OrdinalIgnoreCase));
                    var OperadorID = Claims.FirstOrDefault(x => x.Type.Equals("OperadorID", StringComparison.OrdinalIgnoreCase));
                    if (Operador is not null)
                    {
                        diagnosticContext.Set("Operador", Operador.Value);
                        diagnosticContext.Set("OperadorID", OperadorID.Value);
                    }

                    var Cliente = Claims.FirstOrDefault(x => x.Type.Equals("Cliente", StringComparison.OrdinalIgnoreCase));
                    var ClienteID = Claims.FirstOrDefault(x => x.Type.Equals("ClienteID", StringComparison.OrdinalIgnoreCase));

                    if (Cliente is not null)
                    {
                        diagnosticContext.Set("Cliente", Cliente.Value);
                        diagnosticContext.Set("ClienteID", ClienteID.Value);
                    }

                }

            };
        }



        protected virtual void UseSwagger(IApplicationBuilder App, IWebHostEnvironment Env)
        {
            App.UseSwagger();
            App.UseSwaggerUI(c =>
            {
                c.DocumentTitle = this.SwaggerSetupInfo.Titulo;
                c.SwaggerEndpoint(
                    this.SwaggerSetupInfo.JsonEndPoint.EndPoint,
                    this.SwaggerSetupInfo.JsonEndPoint.Nome);
                c.RoutePrefix = this.SwaggerSetupInfo.Route;
                c.DisplayRequestDuration();
                c.DefaultModelsExpandDepth(-1);

                if (!this.SwaggerSetupInfo.CSSInject.IsNullOrEmpty())
                {
                    c.InjectStylesheet(this.SwaggerSetupInfo.CSSInject);
                }

                if (!this.SwaggerSetupInfo.JSInject.IsNullOrEmpty())
                {
                    c.InjectJavascript("/assets/scripts/jquery-3.6.0.min.js");
                    c.InjectJavascript(this.SwaggerSetupInfo.JSInject);
                }

                c.ConfigObject.AdditionalItems.Add("operationsSorter", "alpha");
                c.ConfigObject.AdditionalItems.Add("tagsSorter", "alpha");

#if DEBUG
                c.EnablePersistAuthorization();
#endif
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);


                c.IndexStream = () => new MemoryStream(Properties.Resources.Swagger);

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