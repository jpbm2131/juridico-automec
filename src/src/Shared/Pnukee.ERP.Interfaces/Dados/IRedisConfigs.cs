namespace Pnukee.ERP.Interfaces.Dados;

public interface IRedisConfigs
{
    bool AbortOnConnectFail { get; set; }
    IRedisHosts[] Hosts { get; set; }
    bool AllowAdmin { get; set; }
    int ConnectionTimeout { get; set; }
    int Database { get; set; }
    bool SSL { get; set; }
    string Password { get; set; }
    uint MaxValueLength { get; set; }
    int PoolSize { get; set; }
    bool IsDefault { get; set; }
}