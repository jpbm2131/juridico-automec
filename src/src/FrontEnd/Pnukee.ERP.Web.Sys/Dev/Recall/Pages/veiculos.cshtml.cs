using System;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class VeiculosModel : ERPPageLayout
    {
        public IActionResult OnGet(int? RecallID)
        {
            var RetValidacao = IniciarRecall(RecallID);
            if (RetValidacao is not null) return RetValidacao;

            MontarGrid();
            CalcularProgresso();
            CalcularBadgesResumo();

            return Page();
        }

        private void CalcularBadgesResumo()
        {
            var Total = AnaliseDeConvocacao.VeiculosSemConvocacao.SafeCount() + AnaliseDeConvocacao.GruposDeConvocacoes.SelectMany(x => x.Convocacoes).SafeCount();
            var TotalNaoIniciados = AnaliseDeConvocacao.VeiculosSemConvocacao.SafeCount();
            var TotalEmProcesso = AnaliseDeConvocacao.GruposDeConvocacoes.Where(ObterStatusEmProcesso).SelectMany(x => x.Convocacoes).Count();
            var TotalAgendados = AnaliseDeConvocacao.GruposDeConvocacoes.Where(ObterStatusAgendado).SelectMany(x => x.Convocacoes).Count();
            var TotalConcluidos = AnaliseDeConvocacao.GruposDeConvocacoes.Where(ObterConcluidos).SelectMany(x => x.Convocacoes).Count();


            var Div = new WebControl("div", "badges-status");
            Div.Controls.Add(CriarResumoBadge(Total, TotalNaoIniciados, 1, "Não Iniciados"));
            Div.Controls.Add(CriarResumoBadge(Total, TotalEmProcesso, 2, "Em Processo"));
            Div.Controls.Add(CriarResumoBadge(Total, TotalAgendados, 3, "Agendados"));
            Div.Controls.Add(CriarResumoBadge(Total, TotalConcluidos, 4, "Concluídos"));

            this.BadgesResumo = Div;
        }

        private WebControl CriarResumoBadge(int Total, double Fracao, int Idx, string Caption)
        {
            byte Percent = 0;

            if (!(Total == 0 || Fracao == 0))
            {
                Percent = Convert.ToByte(Math.Round(Fracao / Total * 100d, 0));
            }

            var Div = new WebControl("div", "badge-status-wrap");
            Div.Append("span", $"badge bg-st-{Idx} badge-mini").InserirTexto(Caption);
            var SP = Div.Append("span");
            SP.Append("strong").InserirTexto(Fracao.ToString(CultureInfo.InvariantCulture));
            SP.Append("small", "ms-1 text-muted").InserirTexto("(" + Percent.ToString("n2") + "%)");

            return Div;

        }

        private bool ObterConcluidos(GruposDeConvocacoes Grupo)
        {
            switch (Grupo.Status)
            {
                case StatusDeConvocacao.CONVOCACAO_NAO_LOCALIZADA:
                case StatusDeConvocacao.NAO_INICIADO:
                case StatusDeConvocacao.AGENDADA:
                case StatusDeConvocacao.BUSCANDO_CONTATO:
                    return false;
                case StatusDeConvocacao.NAO_CONCLUSIVEL:
                case StatusDeConvocacao.JA_EFETUADA_INTERNO:
                case StatusDeConvocacao.JA_EFETUADA_EXTERNO:
                case StatusDeConvocacao.SEM_INTERESSE:
                case StatusDeConvocacao.VEICULO_FORA_CIRCULACAO:
                case StatusDeConvocacao.RECALL_EFETUADO:
                    return true;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private bool ObterStatusAgendado(GruposDeConvocacoes Grupo)
        {
            switch (Grupo.Status)
            {
                case StatusDeConvocacao.AGENDADA:
                    return true;
                case StatusDeConvocacao.CONVOCACAO_NAO_LOCALIZADA:
                case StatusDeConvocacao.NAO_INICIADO:
                case StatusDeConvocacao.BUSCANDO_CONTATO:
                case StatusDeConvocacao.NAO_CONCLUSIVEL:
                case StatusDeConvocacao.JA_EFETUADA_INTERNO:
                case StatusDeConvocacao.JA_EFETUADA_EXTERNO:
                case StatusDeConvocacao.SEM_INTERESSE:
                case StatusDeConvocacao.VEICULO_FORA_CIRCULACAO:
                case StatusDeConvocacao.RECALL_EFETUADO:
                    return false;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private bool ObterStatusEmProcesso(GruposDeConvocacoes Grupo)
        {

            switch (Grupo.Status)
            {
                case StatusDeConvocacao.BUSCANDO_CONTATO:
                    return true;
                case StatusDeConvocacao.CONVOCACAO_NAO_LOCALIZADA:
                case StatusDeConvocacao.NAO_INICIADO:
                case StatusDeConvocacao.AGENDADA:
                case StatusDeConvocacao.NAO_CONCLUSIVEL:
                case StatusDeConvocacao.JA_EFETUADA_INTERNO:
                case StatusDeConvocacao.JA_EFETUADA_EXTERNO:
                case StatusDeConvocacao.SEM_INTERESSE:
                case StatusDeConvocacao.VEICULO_FORA_CIRCULACAO:
                case StatusDeConvocacao.RECALL_EFETUADO:
                    return false;
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        private void CalcularProgresso()
        {
            double Total = AnaliseDeConvocacao.VeiculosSemConvocacao.SafeCount() + AnaliseDeConvocacao.GruposDeConvocacoes.SelectMany(x => x.Convocacoes).SafeCount();
            double Feitas = AnaliseDeConvocacao.GruposDeConvocacoes.Where(x => x.StatusDeConclusao).SelectMany(X => X.Convocacoes).Count();

            byte Percent = 0;
            if (!(Total == 0 || Feitas == 0))
            {
                Percent = Convert.ToByte(Math.Round(Feitas / Total * 100d, 0));
            }

            this.ProgressProgresso = new ProgressBarWebControl(Percent, "bg-teal")
            {
                PercentualTextTemplate = "{0} das convocações concluídas",
                AutoHeight = true
            };
            this.ProgressProgresso.AddClass("pb-progresso");

        }
        private void MontarGrid()
        {
            this.GridVeiculos = new GridVeiculosWebControl(this.AnaliseDeConvocacao, Sessao.Operador.RegistroID);
        }

        public VeiculosModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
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
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Recalls", "Recall/Operacional/Veículos/", "fa-light fa-car-on", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("46511529-5a55-4bdd-875a-d719dcae365d");
        }

        #endregion

        public GridVeiculosWebControl GridVeiculos { get; set; }

        private IActionResult IniciarRecall(int? RecallID)
        {
            if (!RecallID.HasValue)
            {
                Log.Warning("Não foi passado o parâmetro recallid");
                return Redirect("/");
            }

            var RetProc = ObterAPIItem<Models.AnaliseDeConvocacao>(
                $"/recall/recall/{RecallID.Value}/operacional", 1,
                new EnumInfoToEnumJsonConverter<StatusDeVeiculo>(),
                new EnumInfoToEnumJsonConverter<StatusDeConvocacao>()
                );
            if (!RetProc)
            {
                if (RetProc.Exception is RequestException Ex)
                {
                    if ((int)Ex.Status == 403)
                    {
                        Log.Warning("Não foi possível carregar os chassis do recall. Provavelmente problema de permissão");
                    } else if ((int)Ex.Status == 404)
                    {
                        Log.Warning("Recall com id " + RecallID.Value + " não localizado");
                    } else
                    {
                        Log.Error(RetProc.Exception, "Ocorreu um erro a requisição dos chassis do recall #" + RecallID.Value);
                    }
                } else
                {
                    Log.Error(RetProc.Exception, "Não foi possível carregar os chassis do recall #" + RecallID.Value);
                }

                Log.Warning("A pagina será redirecionada para a listagem de recalls");
                return Redirect("/recall/");
            }

            if (RetProc.Retorno.GruposDeConvocacoes.SafeCount() == 0 && RetProc.Retorno.VeiculosSemConvocacao.SafeCount() == 0)
            {
                Log.Warning("Foi localizado o recall #" + RecallID + " porém nenhum chassi foi adicionado para convocação.");
                return Redirect("/recall/");
            }

            this.AnaliseDeConvocacao = RetProc.Retorno;

            return null;
        }

        public Models.AnaliseDeConvocacao AnaliseDeConvocacao { get; set; }
        public ProgressBarWebControl ProgressProgresso { get; set; }
        public WebControl BadgesResumo { get; set; }
    }
}
