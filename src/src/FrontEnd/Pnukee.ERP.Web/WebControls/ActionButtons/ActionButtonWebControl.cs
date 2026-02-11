namespace Pnukee.ERP.Web.WebControls
{
    public class ActionButtonWebControl : WebControl, IAttributeContainer
    {
        public ActionButtonWebControl(string IconClass, string Action) : base("i", "action-button")
        {
            this.IconClass = IconClass ?? throw new ArgumentNullException(nameof(IconClass));
            this.Action = Action ?? throw new ArgumentNullException(nameof(Action));
        }
        public ActionButtonWebControl(string IconClass, string Action, string Caption) : base("i", "action-button")
        {
            this.IconClass = IconClass ?? throw new ArgumentNullException(nameof(IconClass));
            this.Action = Action ?? throw new ArgumentNullException(nameof(Action));
            this.Title = Caption;
        }

        public string IconClass { get; }
        public string Action { get; }
        public string Title { get; set; }
        public bool Disabled { get; set; }
        protected override void ContruirComponente()
        {

            var Css = this.CssClass;
            this.CssClass = string.Empty;

            this.AddClass(this.IconClass);

            this.AddClass("js-action-button");
            this.AddClass("js-act-" + this.Action);


            this.AddAttribute("data-action", this.Action.ToLowerInvariant());

            if (Disabled)
            {
                this.AddClass("disabled");
            }

            this.AddClass(Css);

            if (!string.IsNullOrWhiteSpace(this.Title))
            {
                this.AddAttribute(new TagAttribute("title", this.Title));
            }


        }

        #region Implementation of IAttributeContainer

        public void SetAttribute(string Nome, string Value)
        {
            this.SetAttribute(Nome, Value);
        }

        public void SetAttribute(TagAttribute Attribute)
        {
            this.AddAttribute(Attribute);
        }

        #endregion
    }
}
