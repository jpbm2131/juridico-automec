using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.TagHelpers;


public class ActionButtonTagHelperContext
{
    public ActionButtonTagHelperContext()
    {
        this.ActionButtons = new List<ActionButtonWebControl>();
    }
    public List<ActionButtonWebControl> ActionButtons { get; }
}


[HtmlTargetElement("actionbuttons")]
[RestrictChildren(
    "actionbutton",
    "okactionbutton",
    "cancelactionbutton",
    "deleteactionbutton",
    "editactionbutton",
    "addactionbutton",
    "webcontrol")]
public class ActionButtonsTagHelper : TagHelperBase
{
    [HtmlAttributeName("botoesdemarcados")]
    public bool BotoesDemarcados { get; set; }
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Reinitialize("", TagMode.StartTagAndEndTag);

        var ActionButtonsCtx = new ActionButtonTagHelperContext();
        context.Items.Add(typeof(ActionButtonTagHelper), ActionButtonsCtx);

        _ = output.GetChildContentAsync().Result;

        var Item = new ActionButtonsWebControl(ActionButtonsCtx.ActionButtons.ToArray())
        {
            BotoesDemarcados = this.BotoesDemarcados
        };

        output.Content.SetHtmlContent(Item.Render());

    }
}