using System.Collections;
using Pnukee.ERP.Web.Modulos.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Modulos.Recall.WebControls
{
    public class GridChassiAllWebControl : GridWebControlBase
    {
        private readonly ConvocacaoDeRecallGridItem[] _GridItems;

        public GridChassiAllWebControl(ConvocacaoDeRecallGridItem[] GridItems) : base(true, false, false)
        {
            _GridItems = GridItems;
        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return _GridItems;
        }
        protected override TBody CriarBody()
        {
            return new TBody(ObterRows());
        }

        private TR[] ObterRows()
        {

            var Rows = new List<TR>();
            foreach (var RowData in _GridItems)
            {
                var SpanPlay = new WebControl("span");
                SpanPlay.Append("i", "fa-solid fa-play");

                var ColChassi = new TD(RowData.Chassi);
                var ColModelo = new TD(RowData.Modelo);
                var ColEstagio = new TD(ObterBadgeEstagio(RowData.Estagio), ColAlinhamentos.CENTRO);
                var ColResponsavel = new TD(RowData.Responsavel?.Nome);
                var ColCidade = new TD(RowData.Cidade.Ou("-"));
                var ColUF = new TD(RowData.UF.Ou("N/D"), ColAlinhamentos.CENTRO);
                var ColInicio = new TD(RowData.Inicio.isNullDate() ? string.Empty : RowData.Inicio.ToString("d"));
                var ColPlay = new TD(SpanPlay, ColAlinhamentos.CENTRO);

                var TR = new TR(ColChassi, ColModelo, ColEstagio, ColResponsavel, ColCidade, ColUF, ColInicio, ColPlay);
                if (RowData.Estagio == EstagiosDeConvocacao.FINALIZADO)
                {
                    TR.AddClass("row-concluida");
                }

                Rows.Add(TR);
            }

            return Rows.ToArray();

        }

        private BadgeWebControl ObterBadgeEstagio(EstagiosDeConvocacao Estagio)
        {


            switch (Estagio)
            {
                case EstagiosDeConvocacao.NAO_INICIADO:
                    return new BadgeWebControl(Estagio.ToNome(), "bg-danger", false, "badge-mini");
                case EstagiosDeConvocacao.BUSCANDO_CONTATO:
                    return new BadgeWebControl(Estagio.ToNome(), "bg-warning", false, "badge-mini");
                case EstagiosDeConvocacao.CONTATO_EFETUADO:
                    return new BadgeWebControl(Estagio.ToNome(), "bg-primary", false, "badge-mini");
                case EstagiosDeConvocacao.FINALIZADO:
                    return new BadgeWebControl(Estagio.ToNome(), "bg-success", false, "badge-mini");
                default:
                    throw new ArgumentOutOfRangeException(nameof(Estagio), Estagio, null);
            }

        }

        protected override THeader CriarHeader()
        {
            return new THeader(TableHeaderRow.Gerar("Chassi", "Modelo", "Estágio", "Responsável", "Cidade", "UF", "Início", ""));

        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            return DefaultConfigs;
        }

        #endregion
    }
}
