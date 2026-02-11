using System;
using System.Collections.Generic;
using System.Linq;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Web.Sys.Dev.Recall.Code;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{

    /// <summary>
    /// Exibe a o grid de veículos para convocação.
    /// </summary>
    public class GridVeiculosWebControl : WebControl, IGridVeiculosDataInnerTableSource
    {
        private readonly AnaliseDeConvocacao _AnaliseDeConvocacao;
        private readonly int _OperadorID;
        private readonly GruposDeConvocacoes[] _GruposDeDados;
        private WebControl _TBody;
        private Serilog.ILogger _Log;

        public GridVeiculosWebControl(AnaliseDeConvocacao AnaliseDeConvocacao, int OperadorID) : base("table", "c-grid-veiculos table")
        {
            _AnaliseDeConvocacao = AnaliseDeConvocacao;
            _OperadorID = OperadorID;
            _GruposDeDados = AnaliseDeConvocacao.GruposDeConvocacoes.OrderBy(x => (int)x.Status).ToArray();
        }

        protected override void ContruirComponente()
        {
            _TBody = this.Append("tbody");

            this.ConstruirMinhasConvocacoes(out bool ContemConvocacoesDoUsuario);
            this.AdicionarGrupoNaoIniciados(_AnaliseDeConvocacao, !ContemConvocacoesDoUsuario);

            foreach (GruposDeConvocacoes Grupo in _GruposDeDados)
            {
                this.ConstruirGrupo(Grupo);
            }

        }

        private void ConstruirMinhasConvocacoes(out bool ContemDados)
        {
            var Grupos = _AnaliseDeConvocacao.GruposDeConvocacoes.Where(ChecarStatusAberto).Where(x => x.Convocacoes.Any(y => y.Operador.RegistroID.Equals(_OperadorID))).ToArray();

            var Agrupamentos = new List<(StatusDeConvocacao Status, ConvocacaoDeGrupo[] Convocacoes)>();

            foreach (GruposDeConvocacoes Grupo in Grupos)
            {
                var Convs = Grupo.Convocacoes.Where(x => x.Operador.RegistroID.Equals(_OperadorID));
                Agrupamentos.Add(new(Grupo.Status, Convs.ToArray()));
            }

            if (!Agrupamentos.Any())
            {
                ContemDados = false;
                return;
            }

            ContemDados = true;
            var OrderedAgrupamentos = Agrupamentos.OrderBy(x => (int)x.Status).ToArray();

            var TD = _TBody.Append("tr", "table-light").Append("td");

            var Container = new WebControl("div", "d-flex");
            Container.Controls.Add(new WebControl("span", "badge badge-status-my").InserirTexto("Minhas Convocações"));

            var divExpand = Container.Append("div", "d-inline-flex ms-auto accordion");
            divExpand.Append("button", "accordion-button collapsed", new[]
            {
                new TagAttribute("data-bs-toggle", "collapse"),
                new TagAttribute("data-bs-target", "#inner-tbl-my"),
                new TagAttribute("aria-expanded", "false"),
                new TagAttribute("type", "button")
            });

            TD.Controls.Add(Container);

            var Div = _TBody.Append("tr", "tr-my").Append("td", "p-0").Append("div", "collapse show", new TagAttribute("id", "inner-tbl-my"));


            foreach (var ConvGrupo in OrderedAgrupamentos)
            {
                var GrupoAdapter = new GruposDeConvocacoes()
                {
                    Status = ConvGrupo.Status,
                    Convocacoes = ConvGrupo.Convocacoes

                };
                var InnerTbls = ModuloGlobal.ObterGridVeiculosInnerTables();
                var InnerTbl = InnerTbls.FirstOrDefault(x => ((IGridVeiculosInnerTable)x).CheckSeRenderizaDoGrupo(GrupoAdapter.Status)) as IGridVeiculosInnerTable;

                if (InnerTbl is null)
                {
                    Log.AddVar("Status de Grupo", GrupoAdapter.Status)
                        .ToWarning($"Não foi possível encontrar a inner table para o status. Os veículos não serão exibidos para este status.");
                    return;
                }

                InnerTbl.AdicionarBadgeRow = true;
                InnerTbl.AdicionarDados(new CustomGrupoSource(ConvGrupo.Convocacoes));

                Div.Controls.Add((WebControl)InnerTbl);

            }



        }

        private class CustomGrupoSource : IGridVeiculosDataInnerTableSource
        {
            private readonly ConvocacaoDeGrupo[] _ConvGrupoConvocacoes;

            public CustomGrupoSource(ConvocacaoDeGrupo[] ConvGrupoConvocacoes)
            {
                _ConvGrupoConvocacoes = ConvGrupoConvocacoes;

            }

            #region Implementation of IGridVeiculosDataInnerTableSource

            public ConvocacaoDeGrupo[] ObterConvocacoesDoGrupo(StatusDeConvocacao GrupoStatus)
            {
                return _ConvGrupoConvocacoes;
            }

            #endregion
        }


        private bool ChecarStatusAberto(GruposDeConvocacoes Grupo)
        {

            switch (Grupo.Status)
            {
                case StatusDeConvocacao.NAO_CONCLUSIVEL:
                case StatusDeConvocacao.JA_EFETUADA_INTERNO:
                case StatusDeConvocacao.JA_EFETUADA_EXTERNO:
                case StatusDeConvocacao.SEM_INTERESSE:
                case StatusDeConvocacao.VEICULO_FORA_CIRCULACAO:
                case StatusDeConvocacao.RECALL_EFETUADO:
                case StatusDeConvocacao.CONVOCACAO_NAO_LOCALIZADA:
                case StatusDeConvocacao.NAO_INICIADO:
                    return false;
                case StatusDeConvocacao.AGENDADA:
                case StatusDeConvocacao.BUSCANDO_CONTATO:
                    return true;
                default:
                    throw new ArgumentOutOfRangeException();
            }





        }

        private void AdicionarGrupoNaoIniciados(AnaliseDeConvocacao AnaliseDeConvocacao, bool ExpandirGrupo)
        {
            var Dados = AnaliseDeConvocacao.VeiculosSemConvocacao;
            if (Dados.SafeCount() == 0) return;


            var TD = _TBody.Append("tr", "table-light").Append("td");

            var Container = new WebControl("div", "d-flex");
            Container.Controls.Add(CriarBadgeDoStatus(StatusDeConvocacao.NAO_INICIADO));

            var divExpand = Container.Append("div", "d-inline-flex ms-auto accordion");
            divExpand.Append("button", "accordion-button collapsed", new[]
            {
                new TagAttribute("data-bs-toggle", "collapse"),
                new TagAttribute("data-bs-target", "#inner-tbl-" + (int)StatusDeConvocacao.NAO_INICIADO),
                new TagAttribute("aria-expanded", "false"),
                new TagAttribute("type", "button")
            });

            TD.Controls.Add(Container);

            var Div = _TBody.Append("tr").Append("td", "p-0").Append("div", ("collapse " + (ExpandirGrupo ? "show" : string.Empty)).Trim(), new TagAttribute("id", "inner-tbl-" + (int)StatusDeConvocacao.NAO_INICIADO));


            var InnerTbl = new WebControl("table", "table table-xs table-hover");

            var TBody = InnerTbl.Append("tbody");
            foreach (VeiculoDeGrupo Veiculo in Dados)
            {

                var TR = TBody.Append("tr");
                TR.Append("td").InserirTexto(Veiculo.Modelo);
                TR.Append("td", "text-center").InserirTexto(Veiculo.Cidade + " / " + Veiculo.UF);
                TR.Append("td", "text-end")
                    .Append("a", null, new TagAttribute("href", "/recall/veiculo/" + Veiculo.RegistroID))
                    .Append("i", "fa-solid fa-play");


            }

            Div.Controls.Add(InnerTbl);
        }

        private void ConstruirGrupo(GruposDeConvocacoes Grupo)
        {
            if (Grupo.Convocacoes.SafeCount() == 0) return;
            var GrupoContainer = this.CriarRowDeGrupo(Grupo);
            this.InserirTabelaDeDados(GrupoContainer, Grupo);

        }

        private ILogger Log
        {
            get
            {
                if (_Log is null)
                {
                    _Log = ModuloGlobal.GlobalLogManager.IniciarContexto(string.Empty).CriarLogger("GridVeiculosWebControl");
                }

                return _Log;
            }
        }
        private WebControl CriarRowDeGrupo(GruposDeConvocacoes Grupo)
        {
            var TD = _TBody.Append("tr", "table-light").Append("td");

            var Container = new WebControl("div", "d-flex");
            Container.Controls.Add(CriarBadgeDoStatus(Grupo.Status));

            var divExpand = Container.Append("div", "d-inline-flex ms-auto accordion");
            divExpand.Append("button", "accordion-button collapsed", new[]
            {
                new TagAttribute("data-bs-toggle", "collapse"),
                new TagAttribute("data-bs-target", "#inner-tbl-" + (int)Grupo.Status),
                new TagAttribute("aria-expanded", "false"),
                new TagAttribute("type", "button")
            });

            TD.Controls.Add(Container);

            return _TBody.Append("tr").Append("td", "p-0").Append("div", "collapse", new TagAttribute("id", "inner-tbl-" + (int)Grupo.Status));

        }
        private void InserirTabelaDeDados(WebControl GrupoContainer, GruposDeConvocacoes Grupo)
        {
            var InnerTbls = ModuloGlobal.ObterGridVeiculosInnerTables();
            var InnerTbl = InnerTbls.FirstOrDefault(x => ((IGridVeiculosInnerTable)x).CheckSeRenderizaDoGrupo(Grupo.Status)) as IGridVeiculosInnerTable;

            if (InnerTbl is null)
            {
                Log.AddVar("Status de Grupo", Grupo.Status)
                    .ToWarning($"Não foi possível encontrar a inner table para o status. Os veículos não serão exibidos para este status.");
                return;
            }

            InnerTbl.AdicionarDados(this);

            GrupoContainer.Controls.Add((WebControl)InnerTbl);

        }

        private WebControl CriarBadgeDoStatus(StatusDeConvocacao Status)
        {
            return new WebControl("span", "badge badge-status-" + (int)Status).InserirTexto(Status.ToNome());

        }



        #region Implementation of IGridVeiculosDataInnerTableSource

        public ConvocacaoDeGrupo[] ObterConvocacoesDoGrupo(StatusDeConvocacao GrupoStatus)
        {
            return _GruposDeDados.FirstOrDefault(x => x.Status == GrupoStatus).Convocacoes;
        }

        #endregion
    }
}
