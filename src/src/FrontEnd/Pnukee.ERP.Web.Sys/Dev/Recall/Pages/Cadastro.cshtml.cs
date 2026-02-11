using System;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Modulos.Recall.Models;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class CadastroModel : ERPPageLayout
    {
        public CadastroModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }


        public void OnGet()
        {
            DefinirEspacoEmDisco();

        }

        private void DefinirEspacoEmDisco()
        {

            var RetEspacoInfo = ObterAPIItem<EspacoEmDisco>("/recall/espacoinfo", 1);
            var CurHeader = this.Html.Header;
            this.Html.Header = new ComplexHeaderWebControl(new ComplexHeaderParams(CurHeader, new EspacoEmDiscoIndicadorWebControl(RetEspacoInfo.Retorno)));
            this.ProgressEspaco = new EspacoEmDiscoIndicadorWebControl(RetEspacoInfo.Retorno);

        }


        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("recall-cadastrar-recall");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Cadastrar Recall", "Recall/Cadastrar Recall", "fa-light fa-car-wrench", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("220761c7-8049-46bd-b71d-a017eaf7023d");
        }


        #endregion

        public EspacoEmDiscoIndicadorWebControl ProgressEspaco { get; set; }
    }
}
