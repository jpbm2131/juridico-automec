using Mapster;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class AnaliseDeConvocacao_Recall
{
    public AnaliseDeConvocacao_Recall(DTOs.Recall Analise)
    {
        Analise.Adapt(this);
    }

    public int RegistroID { get; set; }
    public string Codigo { get; set; }
    public string Motivo { get; set; }
    public DateTime DataCadastro { get; set; }
}