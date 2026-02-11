using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Recall.DTOs;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class StatusDeLista : IResponseModel
    {
        public StatusDeLista(StatusDeListaDeRecall Status)
        {
            this.Status = new EnumInfo<StatusDeListaDeRecall>((int)Status);
        }
        public EnumInfo<DTOs.StatusDeListaDeRecall> Status { get; set; }
    }
}
