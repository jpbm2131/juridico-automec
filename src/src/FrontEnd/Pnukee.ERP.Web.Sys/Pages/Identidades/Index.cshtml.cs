using System;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Elementos;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Pages.Identidades
{
    public class IndexModel : ERPPageLayout
    {
        public void OnGet()
        {

            this.Perfil = new PerfilModel();

            Perfil.Nome = "Eleison";


            this.CardGrid = CriarCardPrincipal();


        }

        private CardWebControl CriarCardPrincipal()
        {
            var CardHeader = new CardHeader(new TituloButton("Operadores do Sistema", new LaddaButtoWebControl()
            {
                Caption = "Adicionar",
                CorClass = "btn-primary",
                IconClass = "fa fa-plus me-2",
                CssClass = "js-btn-add"
            }));

            return new CardWebControl(
                new GridOperadoresWebControl(Array.Empty<GridOperadoresWebControl.GridOperadorItem>()),
                CardHeader
                );


        }

        public IndexModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {



        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return true;  // Sessao.ChecarPermissao("Gerenciar Operadores");
        }

        #endregion

        public PerfilModel Perfil { get; set; }


        public class PerfilModel
        {
            public string Nome { get; set; }
        }

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams(
                "Gerenciamento de Operadores",
                "Operadores/Gerenciar/Cadastro",
                "fa-regular fa-users",
                null
            ));
        }

        protected override Guid ObterMenuID()
        {
            return Guid.Empty;
        }

        #endregion


        public CardWebControl CardGrid { get; private set; }
    }


}
