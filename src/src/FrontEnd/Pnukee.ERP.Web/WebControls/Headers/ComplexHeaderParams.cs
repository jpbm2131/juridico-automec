namespace Pnukee.ERP.Web.WebControls.Headers;

public class ComplexHeaderParams : SimpleHeaderParams, IComplexHeaderParams
{
    public ComplexHeaderParams(string Titulo, string BroadCrumb, string IconClass, string HelpLink, WebControl WebControl) : base(Titulo, BroadCrumb, IconClass, HelpLink)
    {
        this.WebControl = WebControl;
    }
    public ComplexHeaderParams(SimpleHeaderWebControl BaseHeder, WebControl WebControl) : this(BaseHeder.Titulo, BaseHeder.BroadCrumb, BaseHeder.IconClass, BaseHeder.HelpLink, WebControl)
    {
    }

    public WebControl WebControl { get; set; }



}