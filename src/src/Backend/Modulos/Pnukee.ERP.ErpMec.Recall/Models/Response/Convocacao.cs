using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class Convocacao
{
    public Convocacao(ConvocacaoAgregada Convocacao, OperadorProvider OperadorSource)
    {
        this.Logs = Convocacao.Logs.Select(x => new LogModelo<StatusDeConvocacao>(x, OperadorSource)).ToArray();
        this.Status = new EnumInfo<StatusDeConvocacao>((int)Convocacao.Status);
        this.Operador = new NomeIndex(OperadorSource.ObterOperador(Convocacao.RefIDs.OperadorID));
        Convocacao.Adapt(this);
    }

    [AdaptIgnore]
    public EnumInfo<StatusDeConvocacao> Status { get; set; }
    [AdaptIgnore]
    public LogModelo<StatusDeConvocacao>[] Logs { get; set; }

    public int RegistroID { get; set; }

    public DateTime DataFim { get; set; }
    public DateTime DataInicio { get; set; }
    [AdaptIgnore]
    public NomeIndex Operador { get; set; }

}