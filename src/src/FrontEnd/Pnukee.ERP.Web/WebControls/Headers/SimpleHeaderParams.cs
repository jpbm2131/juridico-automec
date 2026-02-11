namespace Pnukee.ERP.Web.WebControls.Headers;

public class SimpleHeaderParams : ISimpleHeaderParams
{
    #region Implementation of ISimpleHeaderParams

    public SimpleHeaderParams(string Titulo, string BroadCrumb, string IconClass, string HelpLink)
    {
        this.Titulo = Titulo ?? throw new ArgumentNullException(nameof(Titulo));
        this.BroadCrumb = BroadCrumb;
        this.IconClass = IconClass;
        this.HelpLink = HelpLink;
    }

    public string Titulo { get; set; }
    public string BroadCrumb { get; set; }
    public string IconClass { get; set; }
    public string HelpLink { get; set; }

    #endregion
}