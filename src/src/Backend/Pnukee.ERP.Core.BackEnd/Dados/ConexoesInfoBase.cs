using Pnukee.ERP.Interfaces.Dados;
using RabbitMQ.Client;
using Serilog;
using StackExchange.Redis.Extensions.Core.Abstractions;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Implementations;

namespace Pnukee.ERP.Core.BackEnd.Dados
{

    public abstract class ConexoesInfoBase
    {
        private readonly string _AppNome;
        private RedisClientFactory _RedisFactory;
        private ConnectionFactory _RabbitFactory;
        private IConnection _RabbitConnection;
        private IRedisDatabase _RedisDatabase;

        protected ConexoesInfoBase(string APPNome)
        {
            _AppNome = APPNome;

        }

        public IRedisDatabase ObterConexaoRedis()
        {

            if (_RedisDatabase is null)
            {
                if (_RedisFactory == null)
                {
                    _RedisFactory = this.InstanciarRedis();
                }

                _RedisDatabase = _RedisFactory.GetDefaultRedisDatabase();

            }

            return _RedisDatabase;
        }

        public IConnection ObterConexaoRabbit()
        {
            if (_RabbitConnection is null)
            {
                if (_RabbitFactory == null)
                {
                    _RabbitFactory = this.InstanciarRabbitFactory();
                }

                _RabbitConnection = _RabbitFactory.CreateConnection();
            }

            return _RabbitConnection;
        }

        private ConnectionFactory InstanciarRabbitFactory()
        {
            var RabbitCfgsSource = this as IRabbitConfigsSource;
            if (RabbitCfgsSource is null) return null;

            var RabbitCfgs = RabbitCfgsSource.RabbitConfigs;
            return new ConnectionFactory
            {
                HostName = RabbitCfgs.Host,
                ClientProvidedName = _AppNome,
                AutomaticRecoveryEnabled = true,
                ContinuationTimeout = TimeSpan.FromMilliseconds(30000),
                Password = RabbitCfgs.Senha,
                Port = RabbitCfgs.TCPPorta,
                RequestedHeartbeat = TimeSpan.FromSeconds(RabbitCfgs.HeartBeatSegundos),
                UserName = RabbitCfgs.Username,
                VirtualHost = RabbitCfgs.VHost,
            };


        }

        private RedisClientFactory InstanciarRedis()
        {

            var RedisCfgs = this as IRedisConfigsSource;
            if (RedisCfgs is null) return null;


            var Cfgs = RedisCfgs.RedisConfigs;

            //https://github.com/imperugo/StackExchange.Redis.Extensions/blob/master/doc/configuration/c-configuration.md
            var Configurations = new[]
            {
                new RedisConfiguration()
                {
                    AbortOnConnectFail = Cfgs.AbortOnConnectFail,
                    Hosts =Cfgs.Hosts.Select(x=> new RedisHost()
                    {
                        Host = x.Host,
                        Port = x.Port

                    }).ToArray(),
                    AllowAdmin = Cfgs.AllowAdmin,
                    ConnectTimeout = Cfgs.ConnectionTimeout,
                    Database = Cfgs.Database,
                    Ssl = Cfgs.SSL,
                    Password = Cfgs.Password,
                    ServerEnumerationStrategy =((RedisConfigs) Cfgs).ServerEnumerationStrategy,
                    MaxValueLength = Cfgs.MaxValueLength,
                    PoolSize = Cfgs.PoolSize,
                    IsDefault = Cfgs.IsDefault,
                    Name = "Conexão Principal"
                }

            };

            return new RedisClientFactory(Configurations, null, new StackExchange.Redis.Extensions.Newtonsoft.NewtonsoftSerializer());

        }

        public Conectores ObterConectores(ILogger Log = null)
        {
            return new Conectores(this, Log);

        }

    }
}
