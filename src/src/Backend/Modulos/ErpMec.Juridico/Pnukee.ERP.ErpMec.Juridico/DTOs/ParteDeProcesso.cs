using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs;

public class ParteDeProcesso : ObjetoNomeIndex
{
    public bool PoloPassivo { get; set; }
    public int ProcessoID { get; set; }
}