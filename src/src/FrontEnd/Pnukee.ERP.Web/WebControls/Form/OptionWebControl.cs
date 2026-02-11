using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form
{
    public class OptionWebControl : WebControl
    {
        public string Texto { get; }
        public string Valor { get; }
        public bool Selected { get; set; }

        public OptionWebControl(string Texto, string Valor) : base("option")
        {
            this.Texto = Texto;
            this.Valor = Valor;
        }

        protected override void ContruirComponente()
        {
            if (!Valor.IsNullOrEmpty())
            {
                this.AddAttribute(new TagAttribute("value", this.Valor));
            }

            if (!Texto.IsNullOrEmpty())
            {
                this.InserirTexto(Texto);
            }

            if (Selected)
            {
                this.AddAttribute(new TagAttribute("selected", "selected"));
                ;
            }
        }

    }
}
