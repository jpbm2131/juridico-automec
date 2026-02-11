using System.Collections;
using Pnukee.ERP.Web.Modulos.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Modulos.Recall.WebControls
{
    public class GridRecallWebControl : GridWebControlBase
    {


        public GridRecallWebControl(RecallDeLista[] Recalls) : base(true, false, false)
        {
            this.Recalls = Recalls;
        }

        public RecallDeLista[] Recalls { get; set; }


        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return this.Recalls;
        }

        protected override TBody CriarBody()
        {
            return new TBody(this.CriarRows());
        }

        private TR[] CriarRows()
        {

            var Ret = new List<TR>();

            foreach (var RecalItem in Recalls)
            {

                Ret.Add(new TR(CriarColunasDeRecall(RecalItem)));

            }

            return Ret.ToArray();

        }

        private TD[] CriarColunasDeRecall(RecallDeLista RecalItem)
        {

            var BadgeTipo = CriarBulletDeTipo(RecalItem.Tipo);
            BadgeTipo.AddClass("badge-mini");

            var ColCodigo = new TD(RecalItem.Codigo);
            var ColEmissao = new TD(RecalItem.Emissao.ToString("d"));
            var ColTipo = new TD(BadgeTipo);
            var ColAssunto = new TD(RecalItem.Assunto);
            var ColResponsavel = new TD(RecalItem.Responsavel.Nome);
            var ColDownloadKey = new TD(CriarDownloadIcon(RecalItem));

            return new[] { ColEmissao, ColCodigo, ColAssunto, ColTipo, ColResponsavel, ColDownloadKey };

        }

        private WebControl CriarDownloadIcon(RecallDeLista RecalItem)
        {
            var Span = new WebControl("span");
            var Icon = Span.Append("i", "fa-light fa-file-arrow-down"); ;
            var A = new WebControl("a", null, new TagAttribute("href", "#"));
            A.Controls.Add(Span);


            return A;
        }

        private WebControl CriarBulletDeTipo(TiposDeRecall RecalItemTipo)
        {
            return RecalItemTipo switch
            {
                TiposDeRecall.INDEFINIDO => new BadgeWebControl(RecalItemTipo.ToNome().ToUpperInvariant(), "#000000", true),
                TiposDeRecall.SEGURANCA => new BadgeWebControl(RecalItemTipo.ToNome().ToUpperInvariant(), "bg-danger", false),
                _ => throw new ArgumentOutOfRangeException(nameof(RecalItemTipo), RecalItemTipo, null)
            };
        }

        protected override THeader CriarHeader()
        {
            return new THeader(this.CriarTHeaderRow());
        }

        private TableHeaderRow CriarTHeaderRow()
        {

            var ColCodigo = new TH("Código");
            var ColEmissao = new TH("Emissão");
            var ColTipo = new TH("Tipo");
            var ColAssunto = new TH("Assunto");
            var ColResponsavel = new TH("Responsável");
            var ColDownloadKey = TH.Vazia;

            return new TableHeaderRow(new[] { ColEmissao, ColCodigo, ColAssunto, ColTipo, ColResponsavel, ColDownloadKey });
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            return DefaultConfigs;
        }

        #endregion
    }
}
