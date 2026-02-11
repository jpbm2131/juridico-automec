using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class Agendamento
{
    public Agendamento(DTOs.Agendamento Agendamento, OperadorProvider OperadorProvider)
    {

        this.Status = new EnumInfo<StatusDeAgendamento>((int)Agendamento.Status);
        this.Logs = Agendamento.Logs.Select(x => new LogModelo<DTOs.StatusDeAgendamento>(x, OperadorProvider)).ToArray();
        this.Operador = new NomeIndex(OperadorProvider.ObterOperador(Agendamento.RefIDs.OperadorID));
        Agendamento.Adapt(this);

    }

    public int RegistroID { get; set; }
    public DateTime Data { get; set; }
    public DateTime DataAgendada { get; set; }
    [AdaptIgnore]
    public NomeIndex Operador { get; set; }
    [AdaptIgnore]
    public EnumInfo<StatusDeAgendamento> Status { get; set; }
    [AdaptIgnore]
    public LogModelo<StatusDeAgendamento>[] Logs { get; set; }
}