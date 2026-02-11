using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs;

public class ProcessoRef : ObjetoIndexado, IObjetoDeCliente
{
    public int ClienteID { get; set; }
    public string Numero { get; set; }
}