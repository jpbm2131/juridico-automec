using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class gvitBuscandoContatoWebControl : gvitBaseWebControl
    {
        public gvitBuscandoContatoWebControl() : base("table", "table table-xs table-hover")
        {

        }

        #region Implementation of IGridVeiculosInnerTable

        public override StatusDeConvocacao StatusResponse => StatusDeConvocacao.BUSCANDO_CONTATO;

        #endregion

        protected override void ContruirComponente()
        {
            var Dados = this.Source.ObterConvocacoesDoGrupo(this.StatusResponse);
            if (Dados.SafeCount() == 0) return;

            var TBody = this.Append("tbody");
            foreach (ConvocacaoDeGrupo c in Dados)
            {

                var TR = TBody.Append("tr");



                TR.Append("td").InserirTexto(c.Veiculo.Modelo);
                InserirLocalizacao(TR, c.Veiculo);
                InserirTDOperador(TR, c.Operador);
                InserirTDBadge(TR);
                InserirTDAction(TR, c);


            }
        }

    }
}
