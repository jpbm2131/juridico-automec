using System;
using System.Collections;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class GridExtratoDeConsultasWebControl : GridWebControlBase
    {
        public ExtratoDeConsulta Extrato { get; }

        public GridExtratoDeConsultasWebControl(ExtratoDeConsulta Extrato) : base(false, false, false, false)
        {
            this.Extrato = Extrato;
            this.AddClass("c-grid-trans");
        }

        private GridExtratoDeConsultasWebControl() : base(false, false, false, true)
        {

        }

        public static GridExtratoDeConsultasWebControl ExibirErro()
        {
            return new GridExtratoDeConsultasWebControl();
        }
        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return Extrato.Extrato ?? Array.Empty<Transacao>();
        }

        protected override TBody CriarBody()
        {
            var Buffer = TBody.CriarBuffer();

            var EhPrimeira = true;

            foreach (Transacao Trans in Extrato.Extrato)
            {
                var Data = Trans.Data.ToString("g");
                var Valor = Trans.Valor.ToString("c2");
                if (EhPrimeira)
                {

                    if (Trans.Valor == 0)
                    {
                        Data = Trans.Data.ToString("d");
                        Valor = "-";
                    }

                    EhPrimeira = false;

                }
                var TDData = new TD(Data, ColAlinhamentos.CENTRO);

                WebControl MotivoWC = new LiteralWebControl(Trans.Motivo);
                if (Trans.Tipo == TransacaoMonetariaTipo.DEBITO)
                {
                    MotivoWC = new WebControl("a", "link-info", new TagAttribute("href", "/recall/veiculo/" + Trans.SourceID)).InserirTexto(Trans.Motivo);
                }

                var TDMotivo = new TD(MotivoWC);
                var TDTipo = new TD(Trans.Tipo.ToString().Substring(0, 1).ToUpperInvariant());
                var TDValor = new TD(Valor, ColAlinhamentos.DIREITA);
                var TDSaldo = new TD(Trans.Saldo.ToString("c2"), ColAlinhamentos.DIREITA);

                TDTipo.AddClass("td-tipo");
                TDValor.AddClass("td-valor");
                TDSaldo.AddClass("td-saldo");

                if (Trans.Saldo >= 0)
                {
                    TDSaldo.AddClass("saldo-p");
                } else
                {
                    TDSaldo.AddClass("saldo-n");
                }

                var TR = new TR(TDData, TDMotivo, TDTipo, TDValor, TDSaldo);
                TR.AddClass("tr-" + Trans.Tipo.ToString().Substring(0, 1).ToLowerInvariant());


                Buffer.Add(TR);
            }

            return new TBody(Buffer.ToArray());
        }

        protected override THeader CriarHeader()
        {
            return new THeader(TableHeaderRow.Gerar("Data:c", "Descrição:e", "Tipo:c", "Valor", "Saldo"));
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.ZebradoLinhas = true;
            DefaultConfigs.Tamanho = TamanhosGrid.MINI;
            return DefaultConfigs;
        }

        #endregion
    }
}
