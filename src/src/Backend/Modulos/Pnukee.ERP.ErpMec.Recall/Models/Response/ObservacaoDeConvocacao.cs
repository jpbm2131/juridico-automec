using Mapster;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class ObservacaoDeConvocacao
{
    public ObservacaoDeConvocacao(DTOs.ObservacaoDeConvocacao Observacao, OperadorProvider OperadorSource)
    {
        this.Operador = new NomeIndex(OperadorSource.ObterOperador(Observacao.RefIDs.OperadorID));
        Observacao.Adapt(this);


    }

    public int RegistroID { get; set; }
    public DateTime Data { get; set; }
    public string Observacao { get; set; }
    [AdaptIgnore]
    public NomeIndex Operador { get; set; }

}