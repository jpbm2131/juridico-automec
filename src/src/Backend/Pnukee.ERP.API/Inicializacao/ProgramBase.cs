using System.Net.Sockets;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Pnukee.ERP.Core.Logs;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Filters;
using Constants = Serilog.Core.Constants;

namespace Pnukee.ERP.API.Inicializacao
{
    public class ProgramBase<T> where T : class
    {


        public ProgramBase(string APPNome, LogConfigs LogConfigs)
        {
            this.APPNome = APPNome;
            this.LogConfigs = LogConfigs;
        }

        public string APPNome { get; }
        public LogConfigs LogConfigs { get; }

        public void Init(string[] Args)
        {
            var _Log = Log.Logger = this.ConfigurarSerilog()
                 .ForContext(Constants.SourceContextPropertyName, this.APPNome);

            try
            {
                _Log.Information("Iniciando a aplicação " + this.APPNome);
                this.CreateHostBuilder(Args)
                    .UseDefaultServiceProvider(options => { })
                    .Build()
                    .Run();
                _Log.Information("Finalizando a aplicação " + this.APPNome);
            } catch (Exception ex)
            {
                _Log.Fatal(ex, $"Host da aplicação {this.APPNome} terminado indeterminadamente");
                throw;
            } finally
            {
                Log.CloseAndFlush();
            }
        }

        private IHostBuilder CreateHostBuilder(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((_, configuration) =>
                {
#if DEBUG
                    var CurrFile = Path.Combine(new FileInfo(typeof(T).Assembly.Location).Directory.Parent.FullName, "Secrets\\secrets.json");
#else
                    var CurrFile = Path.Combine(new FileInfo(typeof(T).Assembly.Location).Directory.FullName, "Secrets\\secrets.json");
#endif

                    if (!File.Exists(CurrFile))
                    {
                        Log.Fatal($"O arquivo secrets.json não existe no caminho: {CurrFile}");
                        throw new InvalidOperationException($"O arquivo secrets.json deve estar disponível no caminho: {CurrFile}");
                    }

                    configuration.AddJsonFile(CurrFile, false);
                })
                .UseSerilog(Log.Logger, false)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    //webBuilder.UseContentRoot("Assets");
                    webBuilder.UseStartup<T>();
                });

        }

        private ILogger ConfigurarSerilog()
        {

            return new LoggerConfiguration()
                .Enrich.FromLogContext()
                .Enrich.WithExceptionDetails()
                .Enrich.WithProperty("ApplicationName", $"{this.APPNome}")
                .Enrich.WithCorrelationId()
                .MinimumLevel.Is(LogEventLevel.Verbose)
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Error)
                .MinimumLevel.Override("MassTransit", LogEventLevel.Debug)
                //.MinimumLevel.Override("Autenticador", LogEventLevel.Warning)
                .WriteTo.Async(o =>
                {
                    if (this.LogConfigs.UDP.Use)
                    {
                        o.Udp("127.0.0.1", this.LogConfigs.UDP.Porta, AddressFamily.InterNetwork, new Serilog.Formatting.Json.JsonFormatter());
                    }

                    var SentryCfgs = this.LogConfigs.Sentry;

                    if (SentryCfgs.Ativo)
                    {

                        if (this.LogConfigs.Sentry is not null)
                        {
                            o.Sentry(
                                SentryCfgs.DSN,
                                minimumEventLevel: SentryCfgs.Level,
                                attachStackTrace: true,
                                debug: SentryCfgs.InDebugMode);
                        }
                    }

                    if (this.LogConfigs.File.Habilitado)
                    {
                        o.File(
                            new Serilog.Formatting.Json.JsonFormatter(),
                            this.LogConfigs.File.Caminho, rollingInterval: RollingInterval.Day,
                            rollOnFileSizeLimit: true);
                    }

                })
                .Filter.ByExcluding(Matching.FromSource("Microsoft.AspNetCore.StaticFiles"))
                .CreateLogger();

        }
    }
}
