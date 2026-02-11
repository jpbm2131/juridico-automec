using Humanizer;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Areas.Juridico.Pages
{
    public class AddProcessoModel : ERPPageLayout
    {


        public AddProcessoModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }
        public void OnGet()
        {

            CarregarNaturezas();
            CarregarUnidades();
            CarregarProbabilidades();
            CarregarStatus();
            CarregarTipos();
            CarregarResultados();
            DefinirBotoesSelects();
            DefinirEspacoEmDisco();

        }

        private void CarregarResultados()
        {
            var RetAPI = ObterAPIItem<ResultadoProcessual[]>("/juridico/resultadosprocessuais", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            this.OptionsResultados = RetAPI.Retorno!.Select(x => new OptionWebControl(x.Nome, x.RegistroID.ToString())).ToArray();

        }

        private void CarregarTipos()
        {
            var RetAPI = ObterAPIItem<TipoProcessual[]>("/juridico/tipos", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            this.OptionsTipos = RetAPI.Retorno!.Select(x => new OptionWebControl(x.Nome, x.RegistroID.ToString())).ToArray();

        }
        private void CarregarStatus()
        {
            var RetAPI = ObterAPIItem<StatusProcessual[]>("/juridico/status", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            this.OptionsStatus = RetAPI.Retorno!.Select(x => new OptionWebControl(x.Nome, x.RegistroID.ToString())).ToArray();

        }

        private void CarregarProbabilidades()
        {
            var RetAPI = ObterAPIItem<Probabilidade[]>("/juridico/probabilidades", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            this.OptionsProbabilidades = RetAPI.Retorno!.Select(x => new OptionWebControl(x.Nome, x.RegistroID.ToString())).ToArray();

        }



        private void CarregarUnidades()
        {
            var RetAPI = ObterAPIItem<Unidade[]>("/juridico/unidades", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            this.OptionsUnidades = RetAPI.Retorno!.Select(x => new OptionWebControl(x.Nome, x.RegistroID.ToString())).ToArray();

        }

        private void DefinirEspacoEmDisco()
        {

            var RetEspacoInfo = ObterAPIItem<EspacoEmDisco>("/juridico/espacoinfo", 1);
            if (!RetEspacoInfo.Sucesso)
            {
                this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            var Espaco = RetEspacoInfo.Retorno;
            var Percentual = Convert.ToInt32(Math.Round(Math.Ceiling((double)Espaco.EspacoUtilizado / Espaco.EspacoContratado * 100), 0));
            var Cor = "bg-teal";

            if (Percentual is >= 70 and < 85)
            {
                Cor = "bg-warning";
            } else if (Percentual >= 80)
            {
                Cor = "bg-danger";
            }

            var GBEspaco = Espaco.EspacoContratado.Bytes();

            this.ProgressBarDeEspaco = new ProgressBarWebControl((byte)Percentual, Cor)
            {
                PreTexto = "Uso:",
                PosTexto = GBEspaco.ToString().Replace(" ", "")
            };

        }

        private void CarregarNaturezas()
        {
            var RetAPI = ObterAPIItem<NaturezaJuridica[]>("/juridico/naturezasjurica", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            this.OptionsNatureza = RetAPI.Retorno!.Select(x => new OptionWebControl(x.Nome, x.RegistroID.ToString())).ToArray();

        }

        private void DefinirBotoesSelects()
        {
            //Botão Natureza
            if (!Sessao.ChecarPermissao("juridico-gerenciar-naturezas")) return;
            this.BtnAdicionarNatureza = new LaddaButtoWebControl()
            {
                IconClass = "fa-solid fa-gear",
                CorClass = "btn-primary",
                CssClass = "js-btn-natureza"
            };

            //Botão Unidades
            if (!Sessao.ChecarPermissao("juridico-gerenciar-unidades")) return;
            this.BtnAdicionarUnidades = new LaddaButtoWebControl()
            {
                IconClass = "fa-solid fa-gear",
                CorClass = "btn-primary",
                CssClass = "js-btn-unidades"
            };

            //Botão Probabilidades
            if (!Sessao.ChecarPermissao("juridico-gerenciar-propabilidades")) return;
            this.BtnAdicionarProbabilidades = new LaddaButtoWebControl()
            {
                IconClass = "fa-solid fa-gear",
                CorClass = "btn-primary",
                CssClass = "js-btn-probabilidade"
            };

            //Botão Resultados
            if (!Sessao.ChecarPermissao("juridico-gerenciar-resultados")) return;
            this.BtnAdicionarResultadoa = new LaddaButtoWebControl()
            {
                IconClass = "fa-solid fa-gear",
                CorClass = "btn-primary",
                CssClass = "js-btn-resultado"
            };

            //Botão Tipos
            if (!Sessao.ChecarPermissao("juridico-gerenciar-tipos")) return;
            this.BtnAdicionarTipos = new LaddaButtoWebControl()
            {
                IconClass = "fa-solid fa-gear",
                CorClass = "btn-primary",
                CssClass = "js-btn-tipos"
            };

            //Botão Status
            if (!Sessao.ChecarPermissao("juridico-gerenciar-status")) return;
            this.BtnAdicionarStatus = new LaddaButtoWebControl()
            {
                IconClass = "fa-solid fa-gear",
                CorClass = "btn-primary",
                CssClass = "js-btn-status"
            };

        }



        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("juridico-cadastrar-processo");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Adicionar Processo", "Jurídico/Adicionar Processo/", "fa-light fa-books-medical", null));
        }

        protected override Guid ObterMenuID()
        {
            return Guid.Empty;
        }

        #endregion

        public OptionWebControl[] OptionsNatureza { get; set; }
        public OptionWebControl[] OptionsUnidades { get; set; }
        public OptionWebControl[] OptionsResultados { get; set; }
        public OptionWebControl[] OptionsProbabilidades { get; set; }
        public OptionWebControl[] OptionsTipos { get; set; }
        public OptionWebControl[] OptionsStatus { get; set; }
        public LaddaButtoWebControl BtnAdicionarNatureza { get; set; }
        public LaddaButtoWebControl BtnAdicionarUnidades { get; set; }
        public LaddaButtoWebControl BtnAdicionarProbabilidades { get; set; }
        public LaddaButtoWebControl BtnAdicionarResultadoa { get; set; }
        public LaddaButtoWebControl BtnAdicionarTipos { get; set; }
        public LaddaButtoWebControl BtnAdicionarStatus { get; set; }

        public WebControl ProgressBarDeEspaco { get; set; }
    }
}
