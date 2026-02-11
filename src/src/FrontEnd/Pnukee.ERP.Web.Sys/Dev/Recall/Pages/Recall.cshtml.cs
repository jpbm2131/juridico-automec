using System;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Modulos.Recall.Models;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.Sys.Dev.Recall.Code.ECharts;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models.ListaStats;
using Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.ERP.Web.WebControls.Headers;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class RecallModel : ERPPageLayout
    {
        private bool _UseMock = false;
        public RecallModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        public IActionResult OnGet(int? RecallID)
        {
            var RetValidacao = IniciarRecall(RecallID);
            if (RetValidacao is not null) return RetValidacao;

            SetarScriptDePagina();

            if (RecallID != null)
            {

                SetarPermissoes(RecallID.Value);
            }

            this.Html.Header = new SimpleHeaderWebControl(new SimpleHeaderParams("Detalhes do Recall " + Recall.Codigo, "Recall/Recall/" + Recall.Codigo, "fa-light fa-car-wrench", null));

            return Page();
        }

        private void CalcularDados(int RecallID)
        {

            if (this.StatusDeLista != StatusDeListaDeRecall.GERADA) return;

            var EndPoint = $"/recall/recall/{RecallID}/operacional";

            if (_UseMock) this.MockRequest();
            var RetProc = ObterAPIItem<Models.AnaliseDeConvocacao>(
               EndPoint, 1,
                new EnumInfoToEnumJsonConverter<StatusDeVeiculo>(),
                new EnumInfoToEnumJsonConverter<StatusDeConvocacao>()
            );
            if (!RetProc)
            {
                this.Log.AddVar("Endpoint", EndPoint).ToError(RetProc.Exception, $"Ocorreu um erro tentando obter o status da convocação do recall #{RecallID}");
                this.ErroDeCargaDeArquivoDeLista = true;
                return;
            }

            this.AnaliseDeConvocacao = RetProc.Retorno;

        }



        private void SetarPermissoes(int RecallID)
        {

            if (this.PermiteEditar)
            {
                FormatarValoresMonetarios();
            }

            if (this.PermiteOperarArquivos)
            {
                DefinirEspacoEmDisco();
                this.AjustarArquivos();
            }

            if (this.PermiteAcessoLista)
            {
                this.SetarStatusDaLista(RecallID);

                if (!this.ErroDeCargaDeArquivoDeLista && this.StatusDeLista == StatusDeListaDeRecall.GERADA)
                {
                    this.CarregarDadosDaLista(RecallID);

                    if (!this.ErroDeCargaDeArquivoDeLista)
                    {
                        this.PrepararDataCharts();
                        CalcularDados(RecallID);
                        this.CarregarGridDeLista();
                    }

                }
            }

        }

        private void SetarStatusDaLista(int RecallID)
        {
            var EndPoint = "/recall/admin/recall/" + RecallID + "/lista/status";

            if (_UseMock) this.MockRequest();
            var RetProc = ObterAPIItem<RecallListaStatus>(EndPoint, 1, new EnumInfoToEnumJsonConverter<StatusDeListaDeRecall>());

            if (!RetProc)
            {
                this.Log.AddVar("Endpoint", EndPoint).ToError(RetProc.Exception, $"Ocorreu um erro tentando obter status da lista do recall #{RecallID}");
                this.ErroDeCargaDeArquivoDeLista = true;
                return;
            }

            this.StatusDeLista = RetProc.Retorno.Status;

        }

        public StatusDeListaDeRecall StatusDeLista { get; set; }

        private void CarregarGridDeLista()
        {
            this.GridEstatisticas = new RecallListaGridWebControl(this.Recall, this.Analise, this.AnaliseDeConvocacao);
        }

        private void CarregarDadosDaLista(int RecallID)
        {

            var EndPoint = $"/recall/admin/recall/{RecallID}/lista/analise";
            var AnaliseRet = ObterAPIItem<AnaliseDeLista>(EndPoint, 1);
            if (!AnaliseRet.Sucesso)
            {
                Log.Error(AnaliseRet.Exception, "Erro obtendo dados do enpoint '{URI}'", EndPoint);
                this.ErroDeCargaDeArquivoDeLista = true;
                return;
            }

            this.Analise = AnaliseRet.Retorno;

        }

        private void PrepararDataCharts()
        {
            this.ScriptDeChart = ConverterScriptDeChart(this.Analise);
        }

        public AnaliseDeLista Analise { get; set; }

        public string ScriptDeChart { get; set; }

        private string ConverterScriptDeChart(AnaliseDeLista Analise)
        {

            var DataItens = Analise.UFs.Select(x => new EChartDataItem(
                (x.UF is null) ? "N/D" : x.UF.Sigla,
                x.QuantidadeDeVeiculos,
                x.Cidades.Select(y => new EChartDataItem(
                    y.Cidade,
                    y.QuantidadeVeiculos
                ))));

            var Serie = new EChartTreeMapSeries(DataItens)
            {
                DrillDownLevel = 1,
                label = new ERPChartLabel()
                {
                    formatter = "{b}\n({@score} Veículos)"
                },
                VisualMin = 10
            };
            var EChart = new EChartOptions(Serie)
            {
                title = new EChartTitle("Mapa de Região")
            };

            return $"<script>window.TreeMapData = {EChart.Serialize()}</script>";
        }


        private void SetarScriptDePagina()
        {
            var SB = new StringBuilder();
            SB.Append("<script>");
            SB.Append("window.PageInfo = {");

            //RecallID
            SB.Append($"RecallID:{this.Recall.RegistroID},");

            //Permissoes
            SB.Append("Permissoes:{");
            SB.Append($"PermiteEditar:{(this.PermiteEditar ? "true" : "false")},");
            SB.Append($"PermiteUpload:{(this.PermiteUpload ? "true" : "false")},");
            SB.Append($"PermiteEnvioLista:{(this.PermiteAcessoLista ? "true" : "false")},");
            SB.Append("}");

            SB.Append("};");
            SB.Append("</script>");

            this.ScriptDePagina = SB.ToString();
        }

        public string ScriptDePagina { get; set; }

        private IActionResult IniciarRecall(int? RecallID)
        {
            if (!RecallID.HasValue)
            {
                Log.Warning("Não foi passado o parâmetro recallid");
                return Redirect("/");
            }


            var RetProc = ObterAPIItem<Models.RecallAdmin>("/recall/admin/recall/" + RecallID.Value, 1);
            if (!RetProc)
            {
                if (RetProc.Exception is RequestException Ex)
                {
                    if ((int)Ex.Status == 403)
                    {
                        Log.Warning("Não foi possível carregar o recall. Provavelmente problema de permissão");
                    } else if ((int)Ex.Status == 404)
                    {
                        Log.Warning("Recall com id " + RecallID.Value + "não localizado");
                    } else
                    {
                        Log.Error(RetProc.Exception, "Ocorreu um erro a requisição do recall #" + RecallID.Value);
                    }
                } else
                {
                    Log.Error(RetProc.Exception, "Não foi possível carregar o recall #" + RecallID.Value);
                }

                return Redirect("/");
            }

            this.Recall = RetProc.Retorno;

            return null;
        }

        private void FormatarValoresMonetarios()
        {
            this.ValorRecall = Recall.Valor.ToString("#,#,#.00", Pnukee.Framework.Net.Extensions.BRCultureInfo);
            this.BonusRecall = Recall.Bonus.ToString("#,#,#.00", Pnukee.Framework.Net.Extensions.BRCultureInfo);
        }

        public Models.RecallAdmin Recall { get; set; }


        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return this.PermiteEditar ||
                   this.PermiteOperarArquivos ||
                   this.PermiteVerDashboar;
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Detalhes do Recall", "Recall/Recall", "fa-light fa-car-wrench", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("220761c7-8049-46bd-b71d-a017eaf7023d");
        }

        #endregion

        private void DefinirEspacoEmDisco()
        {
            var RetEspacoInfo = ObterAPIItem<EspacoEmDisco>("/recall/espacoinfo", 1);
            var CurHeader = this.Html.Header;
            this.Html.Header = new ComplexHeaderWebControl(new ComplexHeaderParams(CurHeader, new EspacoEmDiscoIndicadorWebControl(RetEspacoInfo.Retorno)));
            this.ProgressEspaco = new EspacoEmDiscoIndicadorWebControl(RetEspacoInfo.Retorno);
        }

        private void AjustarArquivos()
        {
            var FilesRet = ObterAPIItem<ArquivoDeRecall[]>($"/recall/recall/{this.Recall.RegistroID}/arquivos", 1);

            if (!FilesRet.Sucesso)
            {
                this.Log.AddVar("RecallID", this.Recall.RegistroID).Error(FilesRet.Exception, "Ocorreu um erro carregando os arquivos do Recall");
                this.ErroDeCargaDeArquivo = true;
                return;
            }

            this.TabelaArquivos = new TabelaDeArquivosWebControl(FilesRet.Retorno);


            this.TabelaArquivos.CriandoRow += this.OnTabelaArquivosCriandoRow;
            this.TabelaArquivos.AddClass("dz-table");
            this.TabelaArquivos.PermiteDownload = this.PermiteDownload;
            this.TabelaArquivos.PermiteDelete = this.PermiteExcluirArquivos;
        }

        private void OnTabelaArquivosCriandoRow(object Sender, RowEventArgs E)
        {
            var T = E.Arquivo;
        }

        public AnaliseDeConvocacao AnaliseDeConvocacao { get; set; }
        public bool ErroDeCargaDeArquivo { get; set; }

        public LaddaButtoWebControl BtnAdicionarTipoRecall { get; set; }
        public OptionWebControl[] OptionsTiposRecall { get; set; }
        public EspacoEmDiscoIndicadorWebControl ProgressEspaco { get; set; }
        public string ValorRecall { get; set; }
        public string BonusRecall { get; set; }
        public bool PermiteEditar => Sessao.ChecarPermissao("recall-editar-recall");

        public bool PermiteOperarArquivos
        {
            get
            {
                return this.PermiteUpload ||
                       this.PermiteDownload;
            }
        }

        public bool PermiteUpload => Sessao.ChecarPermissao("recall-permite-upload");
        public bool PermiteExcluirArquivos => Sessao.ChecarPermissao("recall-excluir-arquivos");
        public bool PermiteDownload => Sessao.ChecarPermissao("recall-baixar-arquivos");
        public bool PermiteVerDashboar => Sessao.ChecarPermissao("recall-stats-view");
        public bool PermiteAcessoLista => Sessao.ChecarPermissao("recall-lista-mgr");
        public TabelaDeArquivosWebControl TabelaArquivos { get; set; }
        public RecallListaGridWebControl GridEstatisticas { get; set; }
        public bool ErroDeCargaDeArquivoDeLista { get; set; }
    }
}