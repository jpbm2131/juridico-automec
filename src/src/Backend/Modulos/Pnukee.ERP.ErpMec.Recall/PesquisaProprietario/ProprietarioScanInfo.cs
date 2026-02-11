using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;

internal class ProprietarioScanInfo : IServicoPago
{
    public Proprietario Proprietario { get; init; }
    public bool SaldoConsmido { get; init; }
    public decimal SaldoRestante { get; init; }
    public decimal CustoPesquisa { get; set; }
    public bool Encontrado => Proprietario is not null;
    public APIResultInfo APIResult { get; set; }

}
internal class DonoDeVeiculoScanInfo : IServicoPago
{
    public DonoDoVeiculo Dono { get; init; }
    public bool SaldoConsmido { get; init; }
    public decimal SaldoRestante { get; init; }
    public decimal CustoPesquisa { get; set; }
    public bool Encontrado => Dono is not null && Dono.UDoc.Valido;
    public APIResultInfo APIResult { get; set; }

}