using Mapster;
using Pnukee.ERP.Core.Responses;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class RecallAdmin : RecallOperacional, IResponseModel
{
    public RecallAdmin(DTOs.Recall Recall) : base(Recall)
    {
        Recall.Adapt(this);
    }

    public decimal Valor { get; set; }


    public decimal Bonus { get; set; }

    public string Observacoes { get; set; }



}