using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
    public class BadgeWebControl : WebControl
    {
        private readonly string _CorClasseCor;
        private readonly bool _InvertForeColor;
        private readonly string _CssClass;

        public BadgeWebControl(string Texto, string CorClasseCor, bool InvertForeColor) : base("span", "badge")
        {
            if (string.IsNullOrWhiteSpace(Texto)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Texto));

            _CorClasseCor = CorClasseCor;
            _InvertForeColor = InvertForeColor;
            this.Texto = Texto;

        }
        public BadgeWebControl(string Texto, string CorClasseCor, bool InvertForeColor, string CssClass) : base("span", "badge")
        {
            if (string.IsNullOrWhiteSpace(Texto)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Texto));

            this.Texto = Texto;
            _CorClasseCor = CorClasseCor;
            _InvertForeColor = InvertForeColor;
            _CssClass = CssClass;


        }

        public string Texto { get; set; }

        protected override void ContruirComponente()
        {

            if (!_CorClasseCor.IsNullOrEmpty())
            {
                if (_CorClasseCor.StartsWith("#"))
                {
                    this.AddAttribute("style", $"background-color:{_CorClasseCor}");
                } else
                {
                    this.AddClass(_CorClasseCor);
                }
            }

            if (_InvertForeColor)
            {
                this.AddClass("badge-inverse-text-color");
            }

            if (!_CssClass.IsNullOrEmpty())
            {
                this.AddClass(_CssClass);
            }

            if (this.Texto is not null)
            {
                InserirTexto(this.Texto);
            }




        }
    }
}
