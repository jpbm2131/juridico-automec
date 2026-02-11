using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
    public class InfoWebControl : WebControl
    {
        private string _Caption;


        public InfoWebControl(string IconClass, string Caption, string Texto)
        {
            this.IconClass = IconClass;
            this.Caption = Caption;
            this.Texto = Texto;
        }

        public bool Horizontal { get; set; }
        public string IconClass { get; set; }

        public string Caption
        {
            get => _Caption;
            set
            {
                if (value.IsNullOrEmpty())
                {
                    throw new InvalidOperationException("O valor não pode ser nulo ou vazio.");
                }

                _Caption = value;
            }
        }

        public string Texto { get; set; }

        protected override void ContruirComponente()
        {
            this.AddClass("c-info-snippet " + (this.Horizontal ? "h" : "v") + "-info-snippet");

            var DivCaption = this.Append("div", "info-snippet-caption fw-semibold");

            if (!this.IconClass.IsNullOrEmpty())
            {
                DivCaption.Append("i", this.IconClass + " me-2");
            }

            DivCaption.InserirTexto(this.Caption);
            this.Append("div", "info-snipet-text").InserirTexto(this.Texto.Ou(string.Empty));
        }

    }
}
