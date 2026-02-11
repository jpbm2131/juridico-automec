using System;
using System.Collections.Generic;
using System.Linq;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models.ListaStats;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class RecallListaGridWebControl : WebControl
    {
        private const int TD_COLS_NUMERO = 5;
        public RecallAdmin Recall { get; }
        public AnaliseDeLista Analise { get; }
        public AnaliseDeConvocacao AnaliseDeConvocacao { get; }

        public RecallListaGridWebControl(RecallAdmin Recall, AnaliseDeLista Analise, AnaliseDeConvocacao AnaliseDeConvocacao) : base("table", "table tbl-estatisticas")
        {
            this.Recall = Recall;
            this.Analise = Analise;
            this.AnaliseDeConvocacao = AnaliseDeConvocacao;
        }


        protected override void ContruirComponente()
        {
            this.CriarRowsUFs();
        }



        private void CriarRowsUFs()
        {
            var TBody = this.Append("tbody");
            var UFsStats = Analise.UFs.Where(x => x.QuantidadeDeVeiculos > 0).OrderByDescending(x => x.QuantidadeDeVeiculos);
            foreach (var UFStats in UFsStats)
            {
                this.CriarRow(TBody, UFStats);
                this.CriarRowCidades(TBody, UFStats);
            }


        }



        #region Tabela Cidades
        private void CriarRowCidades(WebControl TBody, AnaliseDeUF UFStats)
        {

            var TD = TBody.Append("tr", "table-border-solid").Append("td", null, new TagAttribute("colspan", TD_COLS_NUMERO.ToString()));
            this.CriarDetailsRowOptions(TD);
            this.CriarTabelaCidades(TD, UFStats);

        }

        private void CriarDetailsRowOptions(WebControl TD)
        {

            var Div = TD.Append("div", "div-options");

            Div.Append("div", "row align-items-start", new[] { new TagAttribute("style", "flex:1;") }).Append("input", "form-control form-control-sm js-input-search", new[]
            {
                new TagAttribute("type", "search"),
                new TagAttribute("placeholder", "Pesquise uma cidade"),
                new TagAttribute("style", "width:360px;")
            });

            Div.Controls.Add(new FormSwitchMiniWebControl()
            {
                Caption = "Exibir todas as cidades",
                Checked = true,
                CssClass = "js-ocultar-cidades"
            });

            Div.Controls.Add(new FormSwitchMiniWebControl()
            {
                Caption = "Exibir percentuais",
                CssClass = "js-ocultar-percentuais"
            });
        }

        private void CriarTabelaCidades(WebControl TD, AnaliseDeUF UFStats)
        {

            var TBody = TD.Append("table", "table table-xs tbl-stats-cidades").Append("tbody");

            var Cidades = UFStats.Cidades.OrderByDescending(x => x.QuantidadeVeiculos);
            foreach (var CidadeStats in Cidades)
            {
                this.CriarRowsCidade(TBody, UFStats, CidadeStats);
            }

        }

        private void CriarRowsCidade(WebControl TBody, AnaliseDeUF UFStats, AnaliseDeCidade CidadeStats)
        {

            var TR = TBody.Append("tr", "js-cidade-row " + (CidadeStats.Convocando ? "js-convocando" : string.Empty), new TagAttribute("id", "A" + BitConverter.ToString(Crypto.MD5HashBytes(SafeUF(UFStats.UF, true) + "_" + CidadeStats.Cidade)).Replace("-", "")));
            var PercTotal = CalcPercent(CidadeStats.QuantidadeVeiculos, UFStats.QuantidadeDeVeiculos);

            var ConvocacoesProcessadas = ObterQuantConvocacoesProcsNaCidade(UFStats.UF, CidadeStats.Cidade);
            var PercProcessado = CalcPercent(ConvocacoesProcessadas, CidadeStats.QuantidadeVeiculos);

            //AdicionarProgressBar(TR, CidadeStats.ConvocacoesProcessadas, 0, CidadeStats.TotalDeChassis);
            AdicionarProgressBar(TR, (int)ObterQuantConvocacoesProcsNaCidade(UFStats.UF, CidadeStats.Cidade), 0, CidadeStats.QuantidadeVeiculos);
            TR.Append("td").InserirTexto(CidadeStats.Cidade);



            CriarTDChassis(TR, CidadeStats.QuantidadeVeiculos, PercTotal);

            if (CidadeStats.Convocando)
            {

                var TD = this.CriarTDPercentual(TR, ConvocacoesProcessadas, PercProcessado, "n0", "Convocações Processadas");
                TD.AddClass("td-cidade-detail");

                //this.CriarTDPercentual(TR, CidadeStats.0, 0, "n0", "Convocações Processadas");
                //this.CriarTDSimples(TR, "-").AddClass("text-center");
                TR.Append("td").Append("span", "badge bg-warning").InserirTexto("Convocação Solicitada");
            } else
            {
                this.CriarTDSimples(TR, "-").AddClass("text-center");

                if (UFStats.UF is not null)
                {
                    var LaddaBtn = new LaddaButtoWebControl()
                    {
                        Caption = "Iniciar Convocação",
                        CorClass = "btn-primary",
                        TamanhoClass = "btn-sm",
                        CssClass = "js-btn-convocar",
                    };

                    LaddaBtn.AddAttribute("data-uf", UFStats.UF.Sigla);
                    LaddaBtn.AddAttribute("data-cidade", CidadeStats.Cidade);

                    TR.Append("td").Controls.Add(LaddaBtn);
                } else
                {
                    TR.Append("td");
                }
            }

        }

        private decimal ObterQuantConvocacoesProcsNaCidade(UF UF, string Cidade)
        {

            if (UF is null || Cidade.IsNullOrEmpty()) return 0;

            return ObterConvocacoeConfirmadasNaUF(UF).Count(x => x.Veiculo.Cidade.Equals(Cidade, StringComparison.OrdinalIgnoreCase));
        }

        private string SafeUF(UF UF, bool UsarSigla)
        {
            return UF is null ? "N/D" : UsarSigla ? UF.Sigla : UF.Nome;
        }

        private WebControl CriarTDPercentual(WebControl TR, decimal Valor, double Percentual, string Formatador, string Title)
        {

            var sValor1 = Valor.ToString(Formatador);

            var TDRet = TR.Append("td");

            var DivContainer = TDRet.Append("div", "d-flex bloco-comparacao-wrap");
            var DivCol1 = DivContainer.Append("div", null, new TagAttribute("title", Title));
            DivCol1.Append("span").InserirTexto(sValor1);
            DivCol1.Append("span", "text-danger text-italic span-perc").InserirTexto($"({Percentual:n2}%)");

            return TDRet;
        }
        #endregion

        private void CriarRow(WebControl TBody, AnaliseDeUF UFStats)
        {
            var TR = TBody.Append("tr", "table-light");

            var PercentualTotal = CalcPercent(UFStats.QuantidadeDeVeiculos, Analise.QuantidadeDeVeiculos);
            var PercentualConvocacoes = CalcPercent(QuantConvocacoesComRecallFeitoNaUF(UFStats.UF), UFStats.QuantidadeDeVeiculos);


            this.CriarTDSimples(TR, SafeUF(UFStats.UF, false));
            this.CriarTDChassis(TR, UFStats.QuantidadeDeVeiculos, PercentualTotal);

            this.CriarTDComparativa(TR, TotalDeAutorizacoesNaUF(UFStats.UF), PercentualConvocacoes, QuantConvocacoesComRecallFeitoNaUF(UFStats.UF), "n0", "Veículos Convocados", "Recalls Confirmados");
            this.CriarTDComparativa(TR, UFStats.MontanteEstimado, PercentualTotal, ObterMontanteCapturadoNoRecall(), "c2", "Montante Estimado", "Montante Capturado");

            //   var PercentualRecall = CalcPercent(UFStats.Convocacoes, UFStats.TotalDeChassis);
            //this.AdicionarProgressBar(TR, 0, (int)PercentualConvocacoes, (int)PercentualTotal);

            var PercentualFeito = CalcPercent(QuantConvocacoesComRecallFeitoNaUF(UFStats.UF), Analise.QuantidadeDeVeiculos);

            this.AdicionarProgressBar(TR, (int)PercentualFeito, (int)PercentualConvocacoes, (int)PercentualTotal);


        }

        private decimal QuantConvocacoesComRecallFeitoNaUF(UF UF)
        {

            if (UF is null) return 0;
            return ObterConvocacoeConfirmadasNaUF(UF).Count();

        }

        private IEnumerable<ConvocacaoDeGrupo> ObterConvocacoeConfirmadasNaUF(UF UF)
        {
            return this.AnaliseDeConvocacao.GruposDeConvocacoes
                .Where(x => x.Status == StatusDeConvocacao.RECALL_EFETUADO || x.Status == StatusDeConvocacao.JA_EFETUADA_INTERNO)
                .SelectMany(x => x.Convocacoes).Where(x => !x.Veiculo.UF.IsNullOrEmpty() && x.Veiculo.UF.Equals(UF.Sigla, StringComparison.OrdinalIgnoreCase));
        }

        private decimal TotalDeAutorizacoesNaUF(UF UF)
        {
            if (UF is null) return 0;

            var Convocacoes = AnaliseDeConvocacao.GruposDeConvocacoes.SelectMany(x => x.Convocacoes).Where(x => !x.Veiculo.UF.IsNullOrEmpty() && x.Veiculo.UF.Equals(UF.Sigla, StringComparison.OrdinalIgnoreCase));
            var Veiculos = AnaliseDeConvocacao.VeiculosSemConvocacao.Where(x => !x.UF.IsNullOrEmpty() && x.UF.Equals(UF.Sigla, StringComparison.OrdinalIgnoreCase));

            return Convocacoes.Count() + Veiculos.Count();

        }


        private decimal ObterMontanteCapturadoNoRecall()
        {

            var TotalRecallsFeitos = this.AnaliseDeConvocacao.GruposDeConvocacoes.Where(x => x.Status == StatusDeConvocacao.RECALL_EFETUADO || x.Status == StatusDeConvocacao.JA_EFETUADA_INTERNO)
                .SelectMany(x => x.Convocacoes)
                .Count();

            return TotalRecallsFeitos * (Recall.Valor + Recall.Bonus);

        }

        private void AdicionarProgressBar(WebControl Tr, int Escala1, int Escala2, int Escala3)
        {





            var TD = Tr.Append("td", "grid-progress");
            var DivProgContainer = TD.Append("div", "progress");
            if (Escala1 > 0)
            {
                DivProgContainer.Append("div", "progress-bar bg-success", new[]
                {
                    new TagAttribute("style",$"width:{Escala1}%"),
                    new TagAttribute("aria-valuemin","0"),
                    new TagAttribute("aria-valuemax","100"),
                    new TagAttribute("aria-valuenow",$"{Escala1}"),
                });
            }

            if (Escala2 > 0)
            {
                var Escala2PB = Escala2 - Escala1;
                DivProgContainer.Append("div", "progress-bar bg-warning", new[]
                {
                    new TagAttribute("style",$"width:{Escala2PB}%"),
                    new TagAttribute("aria-valuemin","0"),
                    new TagAttribute("aria-valuemax","100"),
                    new TagAttribute("aria-valuenow",$"{Escala2}"),
                });
            }

            if (Escala3 > 0)
            {
                var Escala3PB = Escala3 - Escala2 - Escala1;
                DivProgContainer.Append("div", "progress-bar bg-primary", new[]
                {
                    new TagAttribute("style",$"width:{Escala3PB}%"),
                    new TagAttribute("aria-valuemin","0"),
                    new TagAttribute("aria-valuemax","100"),
                    new TagAttribute("aria-valuenow",$"{Escala3}"),
                });
            }
        }

        private void CriarTDComparativa(WebControl TR, decimal Valor1, double Percentual1, decimal Valor2, string Formatador, string TitleValor1, string TitleValor2)
        {
            var Perc2 = CalcPercent(Valor2, Valor1);
            CriarTDComparativa(TR, Valor1, Percentual1, Valor2, Perc2, Formatador, TitleValor1, TitleValor2);
        }

        private void CriarTDComparativa(WebControl TR, decimal Valor1, double Percentual1, decimal Valor2, double Percentual2, string Formatador, string TitleValor1, string TitleValor2)
        {

            var sValor1 = Valor1.ToString(Formatador);
            var sValor2 = Valor2.ToString(Formatador);


            var DivContainer = TR.Append("td").Append("div", "d-flex bloco-comparacao-wrap");
            var DivCol1 = DivContainer.Append("div", null, new TagAttribute("title", TitleValor1));
            DivCol1.Append("span").InserirTexto(sValor1);
            DivCol1.Append("span", "text-danger text-italic span-perc").InserirTexto($"({Percentual1:n2}%)");

            var DivCol2 = DivContainer.Append("div", null, new TagAttribute("title", TitleValor2));
            DivCol2.Append("span").InserirTexto(sValor2);
            DivCol2.Append("span", "text-danger text-italic span-perc").InserirTexto($"({Percentual2:n2}%)");

        }

        private void CriarTDChassis(WebControl TR, int Total, double Percentual)
        {
            var DivQntChassis = TR.Append("td").Append("div");
            DivQntChassis.Append("span").InserirTexto("Chassis".Pluralize("i", "is", Total, true));
            DivQntChassis.Append("span", "text-danger text-italic span-perc").InserirTexto($"({Percentual:n2}%)");

        }

        private WebControl CriarTDSimples(WebControl TR, string Conteudo)
        {

            return TR.Append("td").InserirTexto(Conteudo);

        }

        private double CalcPercent(decimal Fracao, decimal Total)
        {
            if (!(Fracao > 0 && Total > 0)) return 0;
            return (double)(Fracao / Total * 100);
        }
    }
}
