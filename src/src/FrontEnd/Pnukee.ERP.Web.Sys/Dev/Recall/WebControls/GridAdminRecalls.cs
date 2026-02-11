using System.Collections;
using Pnukee.ERP.Interfaces.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class GridAdminRecalls : GridWebControlBase
    {
        private readonly RecallAdminListItem[] _Recalls;


        public GridAdminRecalls(DataListModel<RecallAdminListItem> Recalls, bool ExibirErro) : base(false, false, false, ExibirErro)
        {
            _Recalls = Recalls?.Itens;
        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return _Recalls;
        }

        protected override TBody CriarBody()
        {
            var TRs = TBody.CriarBuffer();

            foreach (var RecallItem in _Recalls)
            {

                var TDCodigo = new TD(RecallItem.Codigo);
                var TDMotivo = new TD(RecallItem.Motivo);
                var TDAtivo = new TD(ObterBadgeAtivo(RecallItem), ColAlinhamentos.CENTRO);
                var TDActions = new TD(GerarActions(RecallItem), ColAlinhamentos.CENTRO);

                var TR = new TR(TDCodigo, TDMotivo, TDAtivo, TDActions);
                TR.AddAttribute(new TagAttribute("data-recall-id", RecallItem.RegistroID.ToString()));
                TR.AddAttribute(new TagAttribute("onclick", $"javascript:(window.location.href='/recall/admin/recall/{RecallItem.RegistroID}')"));
                TRs.Add(TR);

            }

            return new TBody(TRs);

        }
        private WebControl GerarActions(RecallAdminListItem Recall)
        {
            var a = new WebControl("a", null, new TagAttribute("href", $"/recall/admin/recall/{Recall.RegistroID}"));
            a.Append("i", "fa-solid fa-play");
            return a;
        }
        protected override THeader CriarHeader()
        {
            return new THeader(TableHeaderRow.Gerar("Código", "Recall", "Ativo:C", ""));
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.Hover = true;
            return DefaultConfigs;
        }

        private WebControl ObterBadgeAtivo(RecallAdminListItem RecallItem)
        {
            return new BadgeWebControl(RecallItem.Ativo ? "Ativo" : "Inativo", $"bg-{(RecallItem.Ativo ? "success" : "danger")}", false);
        }

        #endregion
    }
}
