using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs;

public class PedidoDeProcesso : ObjetoIndexado
{
    public string Pedido { get; set; }
    public int ProcessoID { get; set; }
}