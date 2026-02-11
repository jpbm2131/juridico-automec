namespace Pnukee.ERP.Web.WebControls.Form
{
    public class FormListaWebControl : WebControl
    {
        public string HtmlButtons { get; }
        public WebControl Select { get; }

        public FormListaWebControl(string HtmlButtons, WebControl Select) : base("div", "input-group")
        {
            this.HtmlButtons = HtmlButtons;
            this.Select = Select;

            this.Controls.Add(Select);
            this.Controls.Add(new LiteralWebControl(HtmlButtons));

        }
    }
}
