using System.Net.Sockets;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Pnukee.ERP.Core.Logs;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Filters;

namespace Pnukee.ERP.Web.Sys.Code.Inicializacao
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
            Log.Logger = this.ConfigurarSerilog()
                .ForContext(Constants.SourceContextPropertyName, this.APPNome);

            try
            {
                Log.Information("Iniciando a aplicação " + this.APPNome);
                this.CreateHostBuilder(Args).Build().Run();
                Log.Information("Finalizando a aplicação " + this.APPNome);
            } catch (Exception ex)
            {
                Log.Fatal(ex, $"Host da aplicação {this.APPNome} terminado indeterminadamente");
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
                    var CurrFile = Path.Combine(new FileInfo(typeof(T).Assembly.Location).Directory.Parent.FullName, "Secrets\\secrets.json");
                    if (!File.Exists(CurrFile))
                    {
                        Log.Fatal($"O arquivo secrets.json não existe no caminho: {CurrFile}");
                        throw new InvalidOperationException($"O arquivo secrets.json deve estar disponível no caminho: {CurrFile}");
                    }

                    configuration.AddJsonFile(CurrFile, false);
                })
                .UseSerilog(Log.Logger)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStaticWebAssets();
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
                .MinimumLevel.Verbose()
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
                                debug: SentryCfgs.DebugMode);
                        }
                    }

                    if (this.LogConfigs.File.Habilitado)
                    {
                        o.File(new Serilog.Formatting.Json.JsonFormatter(),
                            this.LogConfigs.File.Caminho,
                            rollingInterval: RollingInterval.Day,
                            rollOnFileSizeLimit: true).MinimumLevel.Debug();
                    }

                })
                .Filter.ByExcluding(Matching.FromSource("Microsoft.AspNetCore.StaticFiles"))
                .CreateLogger();

        }
    }
}
