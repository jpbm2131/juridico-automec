using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.WebControls
{
    public class GridProcessosWebControl : WebControl
    {
        public ProcessoDeListagem[] Processos { get; }

        public GridProcessosWebControl(ProcessoDeListagem[] Processos) : base("table", "table table-xs grid-processos js-grid-processos")
        {
            this.Processos = Processos;
        }


        protected override void ContruirComponente()
        {
            CriarTHeader();
            var TBody = this.Append("tbody");

            foreach (var Processo in this.Processos)
            {
                TBody.Controls.Add(CriarTR(Processo));
            }
        }

        private int QuantColunas { get; set; }

        private void CriarTHeader()
        {
            var Thead = this.Append("thead");

            var TR = Thead.Append("tr");
            TR.Append("th", null, new TagAttribute("data-ord", "número")).InserirTexto("Processo");
            TR.Append("th", null, new TagAttribute("data-ord", "nome")).InserirTexto("Parte");
            TR.Append("th", "text-center", new TagAttribute("data-ord", "comarca")).InserirTexto("Comarca");
            TR.Append("th", "text-center", new TagAttribute("data-ord", "natureza")).InserirTexto("Natureza");
            TR.Append("th", "text-center", new TagAttribute("data-ord", "valor")).InserirTexto("Valor da Causa");
            TR.Append("th", "text-center", new TagAttribute("data-ord", "unidade")).InserirTexto("Unidade");
            TR.Append("th", "text-center", new TagAttribute("data-ord", "probabilidade")).InserirTexto("Probabilidade");
            TR.Append("th", "text-center", new TagAttribute("data-ord", "resultado")).InserirTexto("Resultado");

            this.QuantColunas = TR.Controls.Count;

            //var TRFilter = Thead.Append("tr", "tr-filter");
            //for (int i = 0; i < this.QuantColunas; i++)
            //{
            //    TRFilter.Append("th", null, new TagAttribute("data-ntn", i.ToString()))
            //        .Append("input", null, new TagAttribute("type", "text"));
            //}
        }

        private WebControl CriarTR(ProcessoDeListagem Processo)
        {
            var TR = new WebControl("tr", null);

            var TD1 = TR.Append("td");
            TD1.Append("a", null, new[] { new TagAttribute("href", "/juridico/processo?processoid=" + Processo.RegistroID) }).InserirTexto(Processo.Numero);

            TD1.Append("input", null, new[]
            {
                new TagAttribute("type", "hidden"),
                new TagAttribute("value", Processo.RegistroID.ToString()),
                new TagAttribute("data-ref", "ProcessoID")
            });

            TR.Append("td").InserirTexto(ObterParte(Processo));
            TR.Append("td", "text-center").InserirTexto(Processo.Comarca.Ou("-"));
            var TDNat = TR.Append("td", "text-center");
            TR.Append("td", "text-end").InserirTexto(ObterValorDaCausa(Processo.ValorDaCausa));

            TR.Append("td", "text-center").InserirTexto((Processo.Unidade is not null) ? Processo.Unidade.Nome : "-");

            var TDProb = TR.Append("td", "text-center");
            var TDResult = TR.Append("td", "text-center");

            TDNat.Controls.Add(this.ObterTag(Processo.Natureza));
            TDProb.Controls.Add(this.ObterTag(Processo.Probabilidade));
            TDResult.Controls.Add(this.ObterTag(Processo.ResultadoProcessual));


            return TR;
        }

        private string ObterValorDaCausa(decimal Valor)
        {
            return (Valor > 0) ? Valor.ToString("c2") : "-";
        }

        private WebControl ObterTag(ITagInfo Tag)
        {
            if (Tag is null) return new LiteralWebControl("-");
            return new WebControl("span", "badge", new[]
            {
                new TagAttribute("style", $"background-color:{Tag.TagBgColor}; color:{Tag.TagFgColor};")
            }).InserirTexto(Tag.Nome);
        }

        private string ObterParte(ProcessoDeListagem Processo)
        {
            return Processo.Partes[0].Nome;
        }
    }
}