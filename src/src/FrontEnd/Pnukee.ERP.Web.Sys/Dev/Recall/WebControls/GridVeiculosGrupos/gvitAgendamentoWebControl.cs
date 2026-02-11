using System;
using System.Linq;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class gvitAgendamentoWebControl : gvitBaseWebControl
    {
        public gvitAgendamentoWebControl() : base("table", "table table-xs table-hover")
        {

        }

        #region Implementation of IGridVeiculosInnerTable

        public override StatusDeConvocacao StatusResponse => StatusDeConvocacao.AGENDADA;

        #endregion

        protected override void ContruirComponente()
        {
            var Dados = this.Source.ObterConvocacoesDoGrupo(this.StatusResponse);
            if (Dados.SafeCount() == 0) return;

            Dados = Dados.OrderBy(x => x.DataAgendamento).ToArray();

            var TBody = this.Append("tbody");
            foreach (ConvocacaoDeGrupo c in Dados)
            {

                var TR = TBody.Append("tr");
                TR.Append("td", "td-data").Controls.Add(ObterAgendameto(c.DataAgendamento));
                TR.Append("td").InserirTexto(c.Veiculo.Modelo);
                InserirLocalizacao(TR, c.Veiculo);
                InserirTDOperador(TR, c.Operador);
                InserirTDBadge(TR);
                InserirTDAction(TR, c);


            }
        }

        private WebControl ObterAgendameto(DateTime? DataAgendamento)
        {
            var Ret = new WebControl("div", "me-2");
            Ret.Append("span").InserirTexto(DataAgendamento.Value.ToString("d"));

            var Atrasado = DataAgendamento.Value.SomenteData()! < DateTime.Now;
            if (Atrasado)
            {
                Ret.Append("span", "badge bg-danger rounded-pill p-1 ms-2", new TagAttribute("title", "Agendamento Expirado")).Append("i", "ph-bell");
            }

            return Ret;
        }
    }
}
