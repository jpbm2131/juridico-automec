using System.Collections;
using System.Collections.Generic;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class GridRecallsOperacionaisWebControl : GridWebControlBase
    {
        private readonly RecallParaConvocacao[] _Recalls;

        public GridRecallsOperacionaisWebControl(RecallParaConvocacao[] Recalls) : base(false, false, false)
        {
            _Recalls = Recalls;
        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return _Recalls;
        }

        protected override TBody CriarBody()
        {

            return new TBody(this.GerarRows());
        }

        private TR[] GerarRows()
        {

            List<TR> Ret = new();

            foreach (var Recall in _Recalls)
            {

                var TD1 = new TD(Recall.Codigo + " - " + Recall.Motivo);
                var TD2 = new TD(Recall.DataCadastro.ToString("g"), ColAlinhamentos.CENTRO);
                var TD3 = new TD(Recall.QuantVeiculos.ToString(), ColAlinhamentos.CENTRO);
                // var TD4 = new TD(GerarConversao(Recall), ColAlinhamentos.CENTRO);
                var TD5 = new TD(GerarActions(Recall), ColAlinhamentos.DIREITA);

                var TR = new TR(TD1, TD2, TD3, TD5);
                TR.AddAttribute(new TagAttribute("onclick", $"javascript:(window.location.href='/recall/{Recall.RegistroID}/veiculos/')"));
                Ret.Add(TR);
            }

            return Ret.ToArray();

        }

        private WebControl GerarActions(RecallParaConvocacao Recall)
        {
            var a = new WebControl("a", null, new TagAttribute("href", $"/recall/{Recall.RegistroID}/veiculos/"));
            a.Append("i", "fa-solid fa-play");
            return a;
        }

        private string GerarConversao(RecallParaConvocacao Recall)
        {
            return "-";
        }


        protected override THeader CriarHeader()
        {
            return new THeader(TableHeaderRow.Gerar("Recall", "Data:c", "Chassis:C", string.Empty));
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            return DefaultConfigs;
        }

        #endregion
    }
}
