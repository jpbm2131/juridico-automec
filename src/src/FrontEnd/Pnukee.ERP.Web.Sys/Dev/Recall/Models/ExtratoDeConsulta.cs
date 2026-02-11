using System;
using System.ComponentModel;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class ExtratoDeConsulta
    {
        public Transacao[] Extrato { get; set; }
    }

    public class Transacao : ObjetoIndexado
    {


        public DateTime Data { get; set; }
        public string Motivo { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public TransacaoMonetariaTipo Tipo { get; set; }
        public int SourceID { get; set; }
    }

    public enum TransacaoMonetariaTipo
    {
        [Description("Crédito")]
        CREDITO = 0,
        [Description("Débito")]
        DEBITO = 1,
    }
}
