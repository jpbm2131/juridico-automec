using Pnukee.ERP.Core.Responses;
#pragma warning disable CS1591

namespace Pnukee.ERP.ErpMec.Juridico.DTOs
{
    public class EspacoEmDisco : IResponseModel
    {
        public EspacoEmDisco(long EspacoContratado)
        {
            this.EspacoContratado = EspacoContratado;
        }

        public long EspacoContratado { get; }
        public long EspacoDisponivel => EspacoContratado - EspacoUtilizado;
        public long Arquivos { get; set; }
        public long EspacoUtilizado { get; set; }
    }
}
