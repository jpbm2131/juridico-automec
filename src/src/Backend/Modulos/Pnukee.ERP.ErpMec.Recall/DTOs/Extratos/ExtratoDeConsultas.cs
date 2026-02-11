using System.ComponentModel;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class ExtratoDeConsultas
    {

        public ExtratoDeConsultas(Transacao[] Transacoes)
        {
            this.Extrato = GerarExtrato(Transacoes);
        }

        private Transacao[] GerarExtrato(Transacao[] Transacoes)
        {

            var TransacoesOrdenadas = Transacoes.OrderBy(x => x.Data).ThenBy(x => x.Tipo);

            var DataInicial = DateTime.Now.AddDays(-45).SomenteData();
            var TransacoesIniciais = TransacoesOrdenadas.Where(x => x.Data < DataInicial).ToArray();

            var SaldoAnterior = TransacoesIniciais.Sum(x =>
            {
                if (x.Tipo == TransacaoMonetariaTipo.DEBITO)
                {
                    return 0 - x.Valor;
                }

                return x.Valor;
            });

            var TransacaoInicial = new Transacao((SaldoAnterior < 0) ? TransacaoMonetariaTipo.DEBITO : TransacaoMonetariaTipo.CREDITO)
            {
                Data = DataInicial,
                Motivo = "Saldo Anterior",
                Saldo = SaldoAnterior,
                Valor = 0
            };


            var TransValidas = TransacoesOrdenadas.Skip(TransacoesIniciais.Count());

            var Ret = new List<Transacao>();
            Ret.Add(TransacaoInicial);

            var TransAnterior = TransacaoInicial;

            foreach (Transacao Trans in TransValidas)
            {
                var CurTrans = new Transacao(Trans, TransAnterior);
                Ret.Add(CurTrans);
                TransAnterior = CurTrans;
            }

            return Ret.ToArray();

        }

        public Transacao[] Extrato { get; }
    }

    public class Transacao : ObjetoIndexado
    {
        public Transacao(TransacaoMonetariaTipo Tipo)
        {
            this.Tipo = Tipo;
        }

        public Transacao(Transacao TransAtual, Transacao TransAnterior)
        {

            if (TransAtual == null) throw new ArgumentNullException(nameof(TransAtual));

            this.Tipo = TransAtual.Tipo;
            this.Data = TransAtual.Data;
            this.Motivo = TransAtual.Motivo;
            this.Valor = TransAtual.Valor;
            this.SourceID = TransAtual.SourceID;
            this.RegistroID = TransAtual.RegistroID;

            decimal SaldoAnterior = 0;
            if (TransAnterior is not null)
            {
                SaldoAnterior = TransAnterior.Saldo;
            }

            if (this.Tipo == TransacaoMonetariaTipo.DEBITO)
            {
                this.Saldo = SaldoAnterior - TransAtual.Valor;
            } else
            {
                this.Saldo = SaldoAnterior + TransAtual.Valor;
            }
        }

        public DateTime Data { get; set; }
        public string Motivo { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public TransacaoMonetariaTipo Tipo { get; }
        public int SourceID { get; set; }

    }

    public enum TransacaoMonetariaTipo
    {
        [Description("Crédito")]
        CREDITO = 0,
        [Description("Débito")]
        DEBITO = 1

    }
}
