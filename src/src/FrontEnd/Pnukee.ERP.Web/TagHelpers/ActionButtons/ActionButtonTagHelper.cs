using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("actionbutton", ParentTag = "actionbuttons")]
    public class ActionButtonTagHelper : TagHelperBase, IAttributeContainer
    {

        public string IconClass { get; set; }
        public string Action { get; set; }
        public bool Disabled { get; set; }
        public string ID { get; set; }
        public string Title { get; set; }

        private readonly List<TagAttribute> _AttrsBuffer = new List<TagAttribute>();

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {

            output.Reinitialize("", TagMode.StartTagAndEndTag);

            var Item = new ActionButtonWebControl(this.IconClass, this.Action)
            {
                Disabled = this.Disabled,
                ID = this.ID,
                Title = this.Title

            };

            if (context.AllAttributes["class"]?.Value != null)
            {
                Item.AddClass(context.AllAttributes["class"].Value.ToString());
            }

            SetDataProps(context, Item);
            //_ = Item.Render();

            if (context.Items.ContainsKey(typeof(ActionButtonTagHelper)))
            {
                ((ActionButtonTagHelperContext)context.Items[typeof(ActionButtonTagHelper)]).ActionButtons.Add(Item);
            }

        }


        #region Implementation of IAttributeContainer

        public void SetAttribute(string Nome, string Value)
        {
            this.SetAttribute(new TagAttribute(Nome, Value));
        }

        public void SetAttribute(TagAttribute Attribute)
        {
            _AttrsBuffer.Add(Attribute);
        }

        #endregion
    }
}
