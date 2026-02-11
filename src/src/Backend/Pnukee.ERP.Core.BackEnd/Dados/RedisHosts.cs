using Pnukee.ERP.Interfaces.Dados;

namespace Pnukee.ERP.Core.BackEnd.Dados;



public class RedisHosts : IRedisHosts
{
    public string Host { get; set; }
    public int Port { get; set; }
}