using Mapster;
using Pnukee.ERP.Core.Responses;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class LicenciamentoOperadores : IResponseModel
    {
        public LicenciamentoOperadores(DTOs.LicenciamentoOperadores Licenciamento)
        {

            Licenciamento.Adapt(this);

        }

        public int Totais { get; set; }
        public int EmUso { get; set; }
        public int Disponiveis { get; set; }

    }
}
