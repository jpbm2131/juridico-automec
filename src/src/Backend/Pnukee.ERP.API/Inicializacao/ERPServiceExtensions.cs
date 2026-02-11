using System.Net.Mail;
using Devart.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Core.BackEnd.Storage;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Notificacoes;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Pnukee.Framework.Net.Utils;
using ILogger = Serilog.ILogger;

namespace Pnukee.ERP.API.Inicializacao
{
    public static class ERPServiceExtensions
    {
        public static void AddStorageProviders(this IServiceCollection Services, ILogger Log, IConfiguration Configuration)
        {


            Services.AddSingleton(Svcs =>
            {

                var Ret = new StorageProviders();
                Ret.Adicionar(new IDriveStorageProvider(Configuration));
                Ret.Adicionar(new BackBlazeStorageProvider(Configuration));
                Ret.Adicionar(new LocalStorageProvider(Configuration));
                return Ret;

            });



        }

        public static void AddAPIConfigs(this IServiceCollection Services, IConfiguration Configuration)
        {
            var Cfgs = Configuration.GetSection("APIS");

            var lstConfigs = new List<APIConfigsContainer>();

            var Configs = Cfgs.GetChildren();
            foreach (var Config in Configs)
            {
                var Secao = Config.GetChildren().First();
                var APINome = Secao.GetValue<string>("APINome");

                lstConfigs.Add(new APIConfigsContainer()
                {
                    APINome = APINome,
                    APIConfigs = Secao

                });
            }

            Services.AddSingleton(lstConfigs.ToArray());
        }
        public static void AddNotificadores(this IServiceCollection Services, ILogger Log, IConfiguration Configuration)
        {


            //Services.AddSingleton(Svcs =>
            //{
            //    var CNInfo = Svcs.GetService<ConexoesInfo>();

            //    if (CNInfo == null)
            //    {
            //        throw new NullReferenceException("A Conexão Info deve ser configurada previamente ao sistema.");
            //    }

            //    var Dispatchers = new NotificacaoDispatchers();
            //    Dispatchers.Adicionar(new FilaDispatcher(CNInfo.ObterConexaoRabbit(), Configuration, Log));
            //    Dispatchers.Adicionar(new PipeDispatcher(CNInfo, Configuration, Log));
            //    Dispatchers.Adicionar(new EmailDispatcher(Configuration, Log));
            //    Dispatchers.Adicionar(new EmailGerencialDispatcher(Configuration, Log));
            //    Dispatchers.Adicionar(new WebHookDispatcher(Configuration, Log));

            //    return Dispatchers;
            //});



        }

        public static void AddConexoes(this IServiceCollection Services, ILogger Log, IConfiguration Configuration, string APPNome)
        {


            var ConexoesInfo = new ConexoesInfo(APPNome);
            var Conexoes = Configuration.GetSection("Conexoes").GetChildren();


            ConexoesInfo.BDInfo = ConfigurarPostgree(Log, Conexoes.FirstOrDefault(x => x.Key.Equals("PostgreSQL")), APPNome);
            if (ConexoesInfo.BDInfo != null)
            {
                var Monitor = new Devart.Data.PostgreSql.PgSqlMonitor()
                {
                    IsActive = Configuration.GetValue<bool>("Conexoes:PostgreSQL:MonitorSQLOn"),

                };

                if (Monitor.IsActive)
                {
                    Monitor.TraceEvent += OnBBEvent;
                }
                Services.AddSingleton(Monitor);


                ConexoesInfo.PostgreeLicenceKey = ObterPostgreeLicenceKey(Log, Conexoes.FirstOrDefault(x => x.Key.Equals("PostgreSQL")));
                var BDI = ConexoesInfo.BDInfo;
                AplicarPostgreeLicence(BDI, ConexoesInfo.PostgreeLicenceKey);
                var Lic = (!ConexoesInfo.PostgreeLicenceKey.IsNullOrEmpty()) ? ConexoesInfo.PostgreeLicenceKey.Substring(0, 10) + "..." : "N/D";

            }

            ConexoesInfo.RedisConfigs = new RedisConfigs();
            Configuration.GetSection("Conexoes:Redis").Bind(ConexoesInfo.RedisConfigs);
            ConexoesInfo.RedisConfigs.Hosts = Configuration.GetSection("Conexoes:Redis:Hosts").Get<RedisHosts[]>();

            ConexoesInfo.RabbitConfigs = new RabbitConfigs();
            Configuration.GetSection("Conexoes:RabbitMQ").Bind(ConexoesInfo.RabbitConfigs);

            Services.AddSingleton(ConexoesInfo);


        }

        private static void OnBBEvent(object Sender, MonitorEventArgs E)
        {




        }

        public static void AddSistema(this IServiceCollection Services, IConfiguration Configuracoes, ILogger Log, string APPNome, Type[] TiposDeAplicacoes)
        {

            //Services.AddSingleton(Svc =>
            //{
            //    new ConfigsRepository(this)~
            //});

            Services.AddScoped<ISistema, Sistema>(Svc =>
            {
                //var LF = Svc.GetService<ILoggerFactory>();
                var CNInfo = Svc.GetService<ConexoesInfo>();

                if (CNInfo == null)
                {
                    throw new NullReferenceException("A Conexão Info deve ser configurados.");
                }

                //var NTFDispatchers = Svc.GetService<NotificacaoDispatchers>();

                //if (NTFDispatchers == null)
                //{
                //    throw new NullReferenceException("O dispatchers de notificação devem ser configurados.");
                //}

                var StorageProviders = Svc.GetService<StorageProviders>();

                if (StorageProviders == null)
                {
                    throw new NullReferenceException("O storages providers devem ser configurados.");
                }

                var APIsConfigs = Svc.GetService<APIConfigsContainer[]>();

                if (APIsConfigs == null)
                {
                    throw new NullReferenceException("As configs de APIs devem ser configurado préviamente.");
                }


                var EmailGerencialInfo = CriarEmailGerencialInfo(Configuracoes);

                var Sistema = new Sistema(APPNome, new LoggerManager(Log), CNInfo, StorageProviders, APIsConfigs, EmailGerencialInfo);
                ((Aplicacoes)Sistema.Aplicacoes).Registrar(TiposDeAplicacoes);

                return Sistema;

            });


        }

        private static EmailInfo CriarEmailGerencialInfo(IConfiguration Configuracoes)
        {

            var DeCfgs = Configuracoes.GetSection("Notificacoes:Dispatchers:EmailGerencial:From");
            var ParaCfgs = Configuracoes.GetSection("Notificacoes:Dispatchers:EmailGerencial:To");
            var BccCfgs = Configuracoes.GetSection("Notificacoes:Dispatchers:EmailGerencial:Bcc");

            var De = new MailAddress(DeCfgs.GetValue<string>("Email"), DeCfgs.GetValue<string>("Nome"));
            var Para = new MailAddress(ParaCfgs.GetValue<string>("Email"), ParaCfgs.GetValue<string>("Nome"));
            MailAddress Bcc = null;

            if (BccCfgs.GetValue<string>("Email") is not null)
            {
                Bcc = new MailAddress(BccCfgs.GetValue<string>("Email"), BccCfgs.GetValue<string>("Nome"));
            }

            var SMTP = new EmailSMTP();
            Configuracoes.GetSection("Notificacoes:Dispatchers:EmailGerencial:SMTP").Bind(SMTP);
            var Ret = new EmailInfo(De, Para, SMTP);

            if (Bcc is not null)
            {
                Ret.Bcc = Bcc;
            }

            return Ret;
        }

        private static void AplicarPostgreeLicence(BDInfo BDInfo, string ConexoesInfoPostgreeLicenceKey)
        {

            var BDI = new BDInfo(new PostgreSQLCnStringProvider())
            {
                BDName = BDInfo.BDName,
                BDSenha = BDInfo.BDSenha,
                BDServer = BDInfo.BDServer,
                BDUser = BDInfo.BDUser,
            };

            var BDConector = new BDConector(BDI, new PostgreSQLBDEngine(ConexoesInfoPostgreeLicenceKey));
            BDConector.ExecutarSQL("Select 1");

        }

        private static BDInfo ConfigurarPostgree(ILogger Logger, IConfigurationSection PostgreConfigs, string AppNome)
        {
            if (PostgreConfigs == null)
            {
                Logger.Warning("Não encontrada configurações de conexão PostgreSQL no arquivo appsettings.json");
                return null;
            }

            Logger.Information("Configurando PostgreSQL");
            var BDServer = PostgreConfigs.GetSection("BDServer").Value;
            var BDName = PostgreConfigs.GetSection("BDName").Value;
            var BDPorta = PostgreConfigs.GetSection("BDPorta").Value;
            var BDUser = PostgreConfigs.GetSection("BDUser").Value;
            var BDSenha = PostgreConfigs.GetSection("BDSenha").Value;

            if (string.IsNullOrEmpty(BDPorta))
            {
                BDPorta = "5432";
            }


            return new BDInfo(new PostgreSQLCnStringProvider())
            {
                AplicacaoNome = StringEx.RemoverAcentos(AppNome),
                BDName = BDName,
                BDServer = BDServer,
                BDUser = BDUser,
                TCPPorta = Convert.ToInt32(BDPorta),
                BDSenha = BDSenha
            };


        }

        private static string ObterPostgreeLicenceKey(ILogger Log, IConfigurationSection PostgreConfigs)
        {
            return PostgreConfigs.GetSection("LicKey").Value;
        }

        public class BundleTableOptions
        {
            public bool UseBundle { get; set; }
            public bool Versionar { get; set; }
        }
    }
}
