using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class RecallOperacional : ObjetoIndexado, IResponseModel
{
    public RecallOperacional(DTOs.Recall Recall)
    {
        Recall.Adapt(this);
    }

    public DateTime DataInformativo { get; set; }

    public string Codigo { get; set; }

    public string Motivo { get; set; }

    public string InstrucoesTecnicasHtml { get; set; }


    public string InstrucoesConvocacaoHtml { get; set; }

}