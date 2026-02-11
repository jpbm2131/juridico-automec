using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form
{
    public class SelectOptionWebControl : WebControl
    {

        public SelectOptionWebControl() : base("option")
        {

        }
        protected override void ContruirComponente()
        {
            if (!this.Value.IsNullOrEmpty())
            {
                this.AddAttribute("value", this.Value);
            }

            this.InserirTexto(this.Text);
        }

        public string Value { get; set; }

        public string Text { get; set; }


    }

}
