namespace Pnukee.ERP.Web.WebControls.Headers
{
    public class ComplexHeaderWebControl : SimpleHeaderWebControl
    {
        public ComplexHeaderWebControl(string Titulo) : base(Titulo)
        {
        }

        public ComplexHeaderWebControl(IComplexHeaderParams Params) : base(Params)
        {
            this.WebControl = Params.WebControl;
        }

        public WebControl WebControl { get; set; }

        protected override void ContruirComponente()
        {
            this.AddClass("page-header page-header-light");

            var SubContainer = this.Append("div", "page-header page-header-light shadow");
            CriarHeaderAreaTitulo(SubContainer, this.WebControl);
            CriarBroadCrumbArea(SubContainer);
        }
    }
}
