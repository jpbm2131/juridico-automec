using System.Text;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.Configs;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("jsconfigs")]
    public class JSConfigsTagHelper : TagHelper
    {

        public IFrontConfigs Configs { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {

            output.Reinitialize("", TagMode.StartTagOnly);

            var SB = new StringBuilder();
            SB.Append("window.FrontConfigs = {");
            SB.Append($"APPNome:'{this.Configs.AppNome}',");

            var APIConfigs = this.Configs as IFrontConfigs;
            if (APIConfigs != null)
            {
                SB.Append($"Token:'{APIConfigs.Token}',");
                SB.Append($"APIUrl:'{APIConfigs.APIUrl}',");
            }

            SB.Append("};");

            output.Content.AppendHtml($"<script>{SB.ToString()}</script>");

        }

    }
}
