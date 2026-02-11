using System;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class IndexModel : ERPPageLayout
    {
        private bool _UseMock = false;

        public void OnGet()
        {

            this.CarregarRecalls();
            if (this.ErroDeCarga) return;

            this.GridRecalls = new GridRecallsOperacionaisWebControl(this.Dados);
        }

        private void CarregarRecalls()
        {
            var EndPoint = "/recall/recalls/";

            if (_UseMock) this.MockRequest();
            var RetItems = ObterAPIItem<RecallParaConvocacao[]>(EndPoint, 1);
            if (!RetItems)
            {
                this.ErroDeCarga = true;
            }

            this.Dados = RetItems.Retorno;

        }

        public RecallParaConvocacao[] Dados { get; set; }
        public bool ErroDeCarga { get; set; }

        public IndexModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("recall-operar");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Recalls", "Recall/Operacional/Lista de Recalls", "fa-light fa-car-on", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("46511529-5a55-4bdd-875a-d719dcae365d");
        }

        #endregion

        public GridRecallsOperacionaisWebControl GridRecalls { get; set; }
    }
}
