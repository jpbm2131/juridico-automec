using System;
using Pnukee.ERP.Interfaces.Models;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class RecallsModel : ERPPageLayout
    {
        public RecallsModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        public void OnGet()
        {


            var RetItens = ObterAPIItem<DataListModel<RecallAdminListItem>>("/recall/admin/recalls", 1);
            if (!RetItens)
            {
                Log.Error(RetItens.Exception, "Não foi possível obter dados do endpoint");
            }

            this.GridRecalls = new GridAdminRecalls(RetItens.Retorno, !RetItens.Sucesso);

        }

        public GridAdminRecalls GridRecalls { get; set; }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("recall-editar-recall");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Recalls do Sistema", "Recall/Recalls", "fa-light fa-car-wrench", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("220761c7-8049-46bd-b71d-a017eaf7023d");
        }

        #endregion


    }
}
