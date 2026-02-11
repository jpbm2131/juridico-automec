using System.Collections;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class GridObservacoes : GridWebControlBase
    {
        private readonly ObservacaoDeConvocacao[] _Observacoes;

        public GridObservacoes(ObservacaoDeConvocacao[] Observacoes) : base(false, false, false, false)
        {
            _Observacoes = Observacoes;
        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return _Observacoes;

        }

        protected override TBody CriarBody()
        {
            var TRs = TBody.CriarBuffer();

            foreach (ObservacaoDeConvocacao Obs in _Observacoes)
            {
                var TD1 = new TD(Obs.Data.ToString("g"));
                var TD2 = new TD(Obs.Operador.Nome);
                var TD3 = new TD(Obs.Observacao);

                TRs.Add(new TR(TD1, TD2, TD3));
            }

            return new TBody(TRs);
        }

        protected override THeader CriarHeader()
        {
            return new THeader(TableHeaderRow.Gerar("Data", "Operador", "Observação"));
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.MensagemVazia = "Não há observações";
            DefaultConfigs.ZebradoLinhas = false;
            return DefaultConfigs;

        }

        #endregion

        protected override void ContruirComponente()
        {
            base.ContruirComponente();
            if (_Observacoes.SafeCount() == 0)
            {
                this.AddClass("d-none");
            }
        }
    }
}
