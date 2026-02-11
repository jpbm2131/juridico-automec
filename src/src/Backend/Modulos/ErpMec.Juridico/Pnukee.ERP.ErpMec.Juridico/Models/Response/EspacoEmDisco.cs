using Mapster;
using Pnukee.ERP.Core.Responses;

#pragma warning disable CS1591

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class EspacoEmDisco : IResponseModel
    {
        public EspacoEmDisco(DTOs.EspacoEmDisco EspacoEmDisco)
        {
            EspacoEmDisco.Adapt(this);
        }
        public long EspacoContratado { get; set; }
        public long EspacoDisponivel { get; set; }
        public long EspacoUtilizado { get; set; }
        public long Arquivos { get; set; }
    }
}
