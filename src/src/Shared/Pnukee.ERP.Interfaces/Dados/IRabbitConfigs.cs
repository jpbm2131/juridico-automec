namespace Pnukee.ERP.Interfaces.Dados;

public interface IRabbitConfigs
{
    public string Host { get; set; }
    public ushort TCPPorta { get; set; }
    public string Senha { get; set; }
    public string Username { get; set; }

    /// <summary>
    /// Quantidade de retentativas no caso de erro.
    /// 0 desabilita a retentativa
    /// </summary>
    public int RetryQuant { get; set; }
    public double RetryDelaySegundos { get; set; }
    public int HeartBeatSegundos { get; set; }
    public string VHost { get; set; }
    public string ConexaoName { get; set; }
    public string FilaPrefixo { get; set; }
}