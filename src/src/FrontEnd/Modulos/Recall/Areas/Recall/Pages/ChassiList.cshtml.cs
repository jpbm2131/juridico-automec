using Pnukee.ERP.Interfaces.Gerais;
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
    public class ChassiListModel : ERPPageLayout
    {
        public void OnGet()
        {
            this.CardGridAll = CriarCardPrincipal();

        }

        public CardWebControl CardGridAll { get; set; }

        private CardWebControl CriarCardPrincipal()
        {

            var RecallItens = ObterConvocacoes();
            var CardHeader = new CardHeader(new TituloControl("Chassis Envolvidos no Recall"));

            var Grid = new GridChassiAllWebControl(RecallItens);

            Grid.ID = "GridAll";
            Grid.AddClass("grid-all");

            return new CardWebControl(
                Grid,
                CardHeader
            );


        }

        private ConvocacaoDeRecallGridItem[] ObterConvocacoes()
        {

            var Item1 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG347063",
                Cidade = "Sorocaba",
                Estagio = EstagiosDeConvocacao.BUSCANDO_CONTATO,
                Inicio = DateTime.Now.AddDays(-2),
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 1,
                Responsavel = new ObjetoNomeIndex(1, "Eleison Christiano"),
                UF = "SP"
            };

            var Item2 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG227619",
                Cidade = "Sumare",
                Estagio = EstagiosDeConvocacao.NAO_INICIADO,
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 2,
                UF = "SP"
            };

            var Item3 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG227619",
                Cidade = "São Paulo",
                Estagio = EstagiosDeConvocacao.CONTATO_EFETUADO,
                Inicio = DateTime.Now.AddHours(-18),
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 1,
                Responsavel = new ObjetoNomeIndex(2, "Camila Souza"),
                UF = "SP"
            };

            var Item4 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG322433",
                Cidade = "Frutal",
                Estagio = EstagiosDeConvocacao.FINALIZADO,
                Inicio = DateTime.Now.AddHours(-13).AddHours(-5).AddMinutes(-12),
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 1,
                Responsavel = new ObjetoNomeIndex(1, "João Moreira"),
                UF = "MG"
            };

            var Item5 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG287395",
                Cidade = "Poá",
                Estagio = EstagiosDeConvocacao.BUSCANDO_CONTATO,
                Inicio = DateTime.Now.AddDays(-3),
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 1,
                Responsavel = new ObjetoNomeIndex(1, "Camila Souza"),
                UF = "SP"
            };

            var Item6 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG354440",
                Cidade = "Praia Grande",
                Estagio = EstagiosDeConvocacao.CONTATO_EFETUADO,
                Inicio = DateTime.Now.AddDays(-1),
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 1,
                Responsavel = new ObjetoNomeIndex(1, "Eleison Christiano"),
                UF = "SP"
            };

            var Item7 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG347063",
                Cidade = "Sorocaba",
                Estagio = EstagiosDeConvocacao.NAO_INICIADO,
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 1,
                UF = "SP"
            };

            var Item8 = new ConvocacaoDeRecallGridItem()
            {
                Chassi = "9BGRR48F0EG350194",
                Cidade = "Capivari",
                Estagio = EstagiosDeConvocacao.FINALIZADO,
                Inicio = DateTime.Now.AddDays(-5),
                Modelo = "CELTA 1.0L LT ADVAN",
                RegistroID = 1,
                Responsavel = new ObjetoNomeIndex(1, "João Moreira"),
                UF = "SP"
            };

            return new[] { Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8 };

        }


        public ChassiListModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return true; // Sessao.ChecarPermissao("recall-operar");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Chassis do Recall", "Recall/Operacional/IT-012GA-22/Lista de Chassis", "fa-light fa-car-on", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("46511529-5a55-4bdd-875a-d719dcae365d");
        }

        #endregion
    }
}
