using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Modulos.Recall.Models;
using Pnukee.ERP.Web.Modulos.Recall.WebControls;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Elementos;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Modulos.Recall.Areas.Recall.Pages
{
    public class RecallsModel : ERPPageLayout
    {
        public void OnGet()
        {

            var Recalls = Array.Empty<RecallDeLista>();
            this.CardGrid = CriarCardPrincipal();
        }

        public RecallsModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        private CardWebControl CriarCardPrincipal()
        {

            var RecallItens = ObterRecalls();
            var CardHeader = new CardHeader(new TituloButton("Recalls Cadastrados", new LaddaButtoWebControl()
            {
                Caption = "Adicionar",
                CorClass = "btn-primary",
                IconClass = "fa fa-plus me-2",
                CssClass = "js-btn-add",
                ID = "btnAdd"
            }));

            return new CardWebControl(
                new GridRecallWebControl(RecallItens),
                CardHeader
            );


        }

        private RecallDeLista[] ObterRecalls()
        {

            if (!Request.Query.ContainsKey("f"))
            {
                return Array.Empty<RecallDeLista>();
            }

            var FakeObj = new RecallDeLista()
            {
                Assunto = "Isolador Acústico do Carpete – Instalação de proteção",
                Codigo = "IT-012GA-22",
                Emissao = new DateTime(2022, 04, 13),
                RegistroID = 1,
                Responsavel = new NomeIndex(1, "Camila Souza"),
                Tipo = TiposDeRecall.SEGURANCA,
                DownloadKey = Guid.NewGuid().ToString()
            };

            return new[] { FakeObj };


        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return true; // Sessao.ChecarPermissao("recall-cadastro");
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

        public WebControl CardGrid { get; set; }
    }
}
