namespace Pnukee.ERP.Web.WebControls.Elementos
{
    public class TituloButton : TituloControl
    {
        public TituloButton(string Titulo, LaddaButtoWebControl Button) : base(Titulo, Button)
        {
        }



        public override string ObterContainerClass()
        {
            return "d-flex align-items-center py-0";
        }

        protected override void ContruirComponente()
        {
            ((WebControl)this.Titulo).AddClass("py-3 mb-0");
            this.Controls.Add((WebControl)Titulo);

            var Div = this.Append("div", "ms-auto my-auto");
            Div.Controls.Add(this.Control);

        }
    }
}
