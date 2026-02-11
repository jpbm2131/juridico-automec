using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;

public class PesquisaDeProprietario
{
    public PesquisaDeProprietario(Proprietario Proprietario, SaldoDeServices[] SaldoDeServices) : this(SaldoDeServices)
    {
        this.Proprietario = Proprietario;
    }
    public PesquisaDeProprietario(SaldoDeServices[] SaldoDeServices)
    {
        this.SaldosDeServices = SaldoDeServices;
    }

    public bool RegistroLocalizado => Proprietario is not null;
    public Proprietario Proprietario { get; set; }
    public SaldoDeServices[] SaldosDeServices { get; }
    public APIResultInfo[] RetornosDeAPI { get; set; }

}