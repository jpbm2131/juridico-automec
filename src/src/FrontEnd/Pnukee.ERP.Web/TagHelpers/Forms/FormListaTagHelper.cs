using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.TagHelpers
{
    public class FormListaContext
    {
        public string ButtonsHtml { get; set; }
    }
    [HtmlTargetElement("formlista")]
    [RestrictChildren("formlistagroup", "option", "webcontrol")]
    public class FormListaTagHelper : FieldTagHelper
    {


        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var listaGroupContext = new FormListaContext();
            context.Items.Add(typeof(FormListaContext), listaGroupContext);

            var content = output.GetChildContentAsync().Result;

            var HtmlContent = RemoveExtraHtml(content.GetContent());

            output.Reinitialize("", TagMode.StartTagOnly);

            var Ctx = (FormListaContext)context.Items[typeof(FormListaContext)];

            var Select = new FormSelectListaWebControl(Ctx.ButtonsHtml)
            {
                CssClass = this.CssClass,
                Caption = this.Caption,
                FormID = this.FormID,
                ColLabelQuant = this.ColLabelQuant,
                ColTextQuant = this.ColTextQuant,
                ValidatorNome = this.ValidatorNome,
                Value = this.Value,
                PlaceHolder = this.Placeholder,
                Requerido = this.CBool(context.AllAttributes["required"]?.Value),
                ReadOnly = this.CBool(context.AllAttributes["readonly"]?.Value),
                DisableMarginBottom = this.CBool(this.DisableMarginBottom)
            };

            if (!HtmlContent.SuperTrim().IsNullOrEmpty())
            {
                Select.AppendHtml(HtmlContent);
            }

            output.Content.SetHtmlContent(Select.Render());


        }

        private string RemoveExtraHtml(string Content)
        {

            var html = Content;

            var InitIdx = html.IndexOf("<!-- ListaGroup -->", StringComparison.OrdinalIgnoreCase);
            var EndIdx = 0;

            if (InitIdx >= 0)
            {
                EndIdx = html.LastIndexOf("<!-- /ListaGroup -->", html.Length, StringComparison.OrdinalIgnoreCase);
                if (EndIdx >= 0)
                {
                    EndIdx -= "<!-- /ListaGroup -->".Length;
                }
            } else
            {
                return html;
            }

            if (EndIdx < InitIdx)
            {
                return html;
            }

            var BtnsHtml = html.Substring(InitIdx, EndIdx + InitIdx);

            return html.Replace(BtnsHtml, string.Empty);

        }



    }
}
