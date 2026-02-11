namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;

public class SaldoDeServices
{
    public SaldoDeServices(string ServiceName, decimal Saldo, decimal Custo, TiposDeConsultaDeProprietario Tipo)
    {
        this.ServiceName = ServiceName;
        this.Saldo = Saldo;
        this.Custo = Custo;
        this.Tipo = Tipo;
    }

    public string ServiceName { get; set; }
    public decimal Saldo { get; set; }
    public decimal Custo { get; set; }
    public TiposDeConsultaDeProprietario Tipo { get; set; }
}

public enum TiposDeConsultaDeProprietario
{
    INDEFINIDO = 0,
    CHASSI = 1,
    PROPRIETARIO = 2
}