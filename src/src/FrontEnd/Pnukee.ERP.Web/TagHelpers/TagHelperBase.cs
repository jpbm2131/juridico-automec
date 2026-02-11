using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.TagHelpers;

public abstract class TagHelperBase : TagHelper
{
    [HtmlAttributeName("class")]
    public string CssClass { get; set; }

    protected void SetDataProps(TagHelperContext context, IAttributeContainer Control)
    {
        var DataProps = context.AllAttributes.Where(x => x.Name.StartsWith("data-"));

        foreach (var Prop in DataProps)
        {
            Control.SetAttribute(new TagAttribute(Prop.Name, Prop.Value.ToString()));
        }
    }

    protected bool CBool(object Attr)
    {
        if (Attr is null)
        {
            return false;
        }

        return Attr.ToString().ToUpper().Equals("TRUE");
    }

}