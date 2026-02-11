using System;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models;

public class Agendamento : ObjetoIndexado
{
    public DateTime Data { get; set; }
    public DateTime DataAgendada { get; set; }
    public StatusDeAgendamento Status { get; set; }
    public bool Expirado => DataAgendada < DateTime.Now;
    public ObjetoNomeIndex Operador { get; set; }
    public LogModelo<StatusDeAgendamento>[] Logs { get; set; }



}