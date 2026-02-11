using System.Text;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.Modulos.Automec.Juridico.WebControls;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.ERP.Web.WebControls.Headers;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Areas.Juridico.Pages
{
    public class ProcessoModel : ERPPageLayout
    {

        public ProcessoModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        public IActionResult OnGet(int? ProcessoID, int? id)
        {
            if (!ProcessoID.HasValue && !id.HasValue)
            {
                Log.Warning("Não foi passado o parâmetro processoid");
                return Redirect("/");
            }

            if (id.HasValue)
            {
                ProcessoID = id.Value;
            }

            var RetProc = ObterAPIItem<Processo>("/juridico/processo/" + ProcessoID.Value, 1);
            if (!RetProc)
            {
                if (RetProc.Exception is RequestException Ex)
                {
                    if ((int)Ex.Status == 403)
                    {
                        Log.Warning("Não foi possível carregar o processo. Provavelmente problema de permissão");
                    } else if ((int)Ex.Status == 404)
                    {
                        Log.Warning("Processo com id " + ProcessoID + "não localizado");
                    } else
                    {
                        Log.Error(RetProc.Exception, "Ocorreu um erro a requisição do processo #" + ProcessoID);
                    }

                } else
                {
                    Log.Error(RetProc.Exception, "Não foi possível carregar o processo #" + ProcessoID);
                }

                return Redirect("/");
            }

            this.Processo = RetProc.Retorno;

            this.ValorCausa = Processo.ValorDaCausa.ToString("#,#,#.00", Pnukee.Framework.Net.Extensions.BRCultureInfo);

            CarregarNaturezas();
            CarregarUnidades();
            CarregarProbabilidades();
            CarregarTipos();
            CarregarStatus();
            CarregarResultados();
            DefinirBotoesSelects();
            DefinirEspacoEmDisco();
            AjustarArquivos();
            AjustarGridPartes();
            AjustarGridPedidos();
            AjustarAudiencias();
            ExibirMensagemPermissao();
            SetarScriptDePagina();

            this.Html.Header = new SimpleHeaderWebControl(new SimpleHeaderParams("Processo " + Processo.Numero, "Jurídico/Processo/" + Processo.Numero, "fa-light fa-scale-balanced", null));

            return Page();

        }

        private void SetarScriptDePagina()
        {


            var SB = new StringBuilder();
            SB.Append("<script>");
            SB.Append("window.PageInfo = {");

            SB.Append($"ProcessoID:{this.Processo.RegistroID}");

            SB.Append("};");
            SB.Append("</script>");

            this.ScriptDePagina = SB.ToString();
        }

        private void AjustarAudiencias()
        {
            this.PermiteManipularAudiencia = Sessao.ChecarPermissao("juridico-manipular-audiencias");
            this.GridAudiencias = new AudienciasWebControl(Processo.Audiencias)
            {
                PermiteEdicao = this.PermiteManipularAudiencia
            };
        }

        private void ExibirMensagemPermissao()
        {
            if (!Sessao.ChecarPermissao("juridico-editar-processos"))
            {
                this.HtmlPermissaoMensagem = "<i class=\"fa-solid fa-ban me-2\"></i>O operador não possui permissão de alteração de processo.";
            }

            this.ClassBtnSalvarProcesso = this.Sessao.ChecarPermissao("juridico-editar-processos") ? string.Empty : "disabled";

        }

        private void AjustarGridPedidos()
        {

            this.GridPedidos = new PedidosWebControl(Processo.Pedidos);
        }



        private void AjustarGridPartes()
        {

            this.GridPartes = new PartesWebControl(Processo.Partes);

        }

        private void AjustarArquivos()
        {
            this.PermiteUpload = Sessao.ChecarPermissao("juridico-editar-processos") && Sessao.ChecarPermissao("juridico-anexar-arquivos");
            this.TabelaArquivos = new TabelaDeArquivosWebControl(this.Processo.Arquivos);
            this.TabelaArquivos.AddClass("dz-table");
            this.TabelaArquivos.PermiteDownload = Sessao.ChecarPermissao("juridico-baixar-arquivos");
            this.TabelaArquivos.PermiteDelete = Sessao.ChecarPermissao("juridico-editar-processos") && Sessao.ChecarPermissao("juridico-excluir-arquivos");
        }

        public Processo Processo { get; set; }


        private void CarregarResultados()
        {
            var RetAPI = ObterAPIItem<ResultadoProcessual[]>("/juridico/resultadosprocessuais", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            var SelID = Processo.ResultadoProcessual?.RegistroID ?? 0;
            this.OptionsResultados = RetAPI.Retorno!.Select(x =>
            {
                var Opt = new OptionWebControl(x.Nome, x.RegistroID.ToString());
                Opt.Selected = x.RegistroID.Equals(SelID);
                return Opt;
            }).ToArray();

        }



        private void CarregarProbabilidades()
        {
            var RetAPI = ObterAPIItem<Probabilidade[]>("/juridico/probabilidades", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            var SelID = Processo.Probabilidade?.RegistroID ?? 0;
            this.OptionsProbabilidades = RetAPI.Retorno!.Select(x =>
            {

                var Opt = new OptionWebControl(x.Nome, x.RegistroID.ToString());
                Opt.Selected = x.RegistroID.Equals(SelID);
                return Opt;

            }).ToArray();

        }



        private void CarregarUnidades()
        {
            var RetAPI = ObterAPIItem<Unidade[]>("/juridico/unidades", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            var SelID = Processo.Unidade?.RegistroID ?? 0;


            this.OptionsUnidades = RetAPI.Retorno!.Select(x =>
            {
                var Opt = new OptionWebControl(x.Nome, x.RegistroID.ToString());
                Opt.Selected = x.RegistroID.Equals(SelID);
                return Opt;
            }).ToArray();

            SelID = Processo.Unidade2?.RegistroID ?? 0;
            this.OptionsUnidades2 = RetAPI.Retorno!.Select(x =>
            {
                var Opt = new OptionWebControl(x.Nome, x.RegistroID.ToString());
                Opt.Selected = x.RegistroID.Equals(SelID);
                return Opt;
            }).ToArray();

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

            var SelID = Processo.Natureza?.RegistroID ?? 0;

            this.OptionsNatureza = RetAPI.Retorno!.Select(x =>
            {
                var Opt = new OptionWebControl(x.Nome, x.RegistroID.ToString());
                Opt.Selected = x.RegistroID.Equals(SelID);
                return Opt;

            }).ToArray();

        }
        private void CarregarTipos()
        {
            var RetAPI = ObterAPIItem<TipoProcessual[]>("/juridico/tipos", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            var SelID = Processo.Tipo?.RegistroID ?? 0;

            this.OptionsTipos = RetAPI.Retorno!.Select(x =>
            {
                var Opt = new OptionWebControl(x.Nome, x.RegistroID.ToString());
                Opt.Selected = x.RegistroID.Equals(SelID);
                return Opt;

            }).ToArray();


        }
        private void CarregarStatus()
        {
            var RetAPI = ObterAPIItem<StatusProcessual[]>("/juridico/status", 1);
            if (!RetAPI.Sucesso)
            {

                //this.ProgressBarDeEspaco = new WebControl("div", "text-danger text-center").InserirTexto("Não foi possível carregar dados de uso de espaço");
                return;
            }

            var SelID = Processo.Status?.RegistroID ?? 0;

            this.OptionsStatus = RetAPI.Retorno!.Select(x =>
            {
                var Opt = new OptionWebControl(x.Nome, x.RegistroID.ToString());
                Opt.Selected = x.RegistroID.Equals(SelID);
                return Opt;

            }).ToArray();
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
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Processo", "Jurídico/Processos/Processo", "fa-light fa-cog", null));
        }

        protected override Guid ObterMenuID()
        {
            return Guid.Empty;
        }

        #endregion

        public OptionWebControl[] OptionsNatureza { get; set; }
        public OptionWebControl[] OptionsUnidades { get; set; }
        public OptionWebControl[] OptionsUnidades2 { get; set; }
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
        public string ValorCausa { get; set; }
        public TabelaDeArquivosWebControl TabelaArquivos { get; set; }
        public PartesWebControl GridPartes { get; set; }
        public PedidosWebControl GridPedidos { get; set; }
        public AudienciasWebControl GridAudiencias { get; set; }
        public string ClassBtnSalvarProcesso { get; set; }
        public string HtmlPermissaoMensagem { get; set; }
        public bool PermiteUpload { get; set; }
        public bool PermiteManipularAudiencia { get; set; }
        public string ScriptDePagina { get; set; }

    }
}
