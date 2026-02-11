using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Recall.DTOs;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class ExtratoDeConsultas : IResponseModel
    {
        public ExtratoDeConsultas(DTOs.ExtratoDeConsultas Extrato)
        {
            this.Extrato = Extrato.Extrato.Select(x => new Transacao(x)).ToArray();
        }

        public Transacao[] Extrato { get; }
    }

    public class Transacao
    {
        public Transacao(DTOs.Transacao Transacao)
        {
            Transacao.Adapt(this);
            this.Tipo = new EnumInfo<TransacaoMonetariaTipo>((int)Transacao.Tipo);
        }

        public DateTime Data { get; set; }
        public string Motivo { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        [AdaptIgnore]
        public EnumInfo<TransacaoMonetariaTipo> Tipo { get; }
        public int SourceID { get; set; }
    }
}
