using Pnukee.ERP.Interfaces.Dados;
using StackExchange.Redis.Extensions.Core.Configuration;

namespace Pnukee.ERP.Core.FrontEnd.Dados;


public class RedisConfigs : IRedisConfigs
{
    public RedisConfigs()
    {
        this.AbortOnConnectFail = true;
        this.AllowAdmin = false;
        this.ConnectionTimeout = 3000;
        this.Database = 1;
        this.ServerEnumerationStrategy = new ServerEnumerationStrategy()
        {
            Mode = ServerEnumerationStrategy.ModeOptions.All,
            TargetRole = ServerEnumerationStrategy.TargetRoleOptions.Any,
            UnreachableServerAction = ServerEnumerationStrategy.UnreachableServerActionOptions.Throw
        };
        this.MaxValueLength = 1024;
        this.PoolSize = 5;
        this.IsDefault = true;

    }

    public bool AbortOnConnectFail { get; set; }
    public IRedisHosts[] Hosts { get; set; }
    public bool AllowAdmin { get; set; }
    public int ConnectionTimeout { get; set; }
    public int Database { get; set; }
    public bool SSL { get; set; }
    public string Password { get; set; }

    public uint MaxValueLength { get; set; }
    public int PoolSize { get; set; }
    public bool IsDefault { get; set; }


    //Isso fica isolado na classe por conta da referência
    public ServerEnumerationStrategy ServerEnumerationStrategy { get; set; }

}