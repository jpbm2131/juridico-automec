using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class PedidoDeProcesso : ObjetoIndexado, IResponseModel
    {

        public PedidoDeProcesso(DTOs.PedidoDeProcesso PedidoDeProcesso)
        {
            PedidoDeProcesso.Adapt(this);
        }

        public string Pedido { get; set; }

    }
}
