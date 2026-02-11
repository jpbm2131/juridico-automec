namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;

internal interface IServicoPago
{
    public bool SaldoConsmido { get; }
    public decimal SaldoRestante { get; }
    public decimal CustoPesquisa { get; set; }
}