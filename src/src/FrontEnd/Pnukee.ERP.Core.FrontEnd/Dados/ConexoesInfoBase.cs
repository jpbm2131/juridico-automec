using Pnukee.ERP.Interfaces.Dados;
using StackExchange.Redis.Extensions.Core.Abstractions;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Implementations;

namespace Pnukee.ERP.Core.FrontEnd.Dados
{

    public abstract class ConexoesInfoBase
    {
        private RedisClientFactory _RedisFactory;



        public IRedisDatabase ObterConexaoRedis()
        {
            if (_RedisFactory == null)
            {
                _RedisFactory = this.InstanciarRedis();
            }

            return _RedisFactory.GetDefaultRedisDatabase();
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
                    Hosts =Cfgs.Hosts.Select(x=> new RedisHost() { Host = "127.0.0.1", Port = 6379 }).ToArray(),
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

        public Conectores ObterConectores()
        {
            return new Conectores(this);

        }

    }
}
