using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs;

public class Audiencia : ObjetoIndexado
{

    public int ProcessoID { get; set; }
    public DateTime Data { get; set; }
    public string Hora { get; set; }
    public string Comarca { get; set; }
}