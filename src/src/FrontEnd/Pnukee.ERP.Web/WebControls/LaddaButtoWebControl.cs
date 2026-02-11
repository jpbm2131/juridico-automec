using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
    public class LaddaButtoWebControl : WebControl, IAttributeContainer
    {
        private readonly List<TagAttribute> _AttrsBuffer = new List<TagAttribute>();
        public LaddaButtoWebControl() : base("button")
        {
        }

        public string Caption { get; set; }
        public string CorClass { get; set; }
        public string TamanhoClass { get; set; }
        public string IconClass { get; set; }
        public bool Disabled { get; set; }
        public string CssClass { get; set; }
        public bool Oculto { get; set; }
        public string Link { get; set; }
        protected override void ContruirComponente()
        {
            var CustomClasses = this.CssClass.Ou(string.Empty);
            var SzClass = string.Empty;
            var CorCls = "btn-primary";
            var DisabledClass = string.Empty;
            var OcultoClass = string.Empty;

            if (!this.TamanhoClass.IsNullOrEmpty())
            {
                SzClass = this.TamanhoClass;
            }

            if (!this.CorClass.IsNullOrEmpty())
            {
                CorCls = this.CorClass;
            }

            if (this.Disabled)
            {
                DisabledClass = "disabled";
            }

            if (this.Oculto)
            {
                OcultoClass = "d-none";
            }

            var Cls = $"btn {SzClass} {CorCls} ladda-button js-spin-button {OcultoClass} {DisabledClass} {CustomClasses}";
            this.AddClass(Cls.SuperTrim());
            this.AddAttributes(new[]
            {
                new TagAttribute("type", "button"),
                new TagAttribute("data-style", "zoom-in")
            });

            if (!this.IconClass.IsNullOrEmpty())
            {
                this.Append("i", this.IconClass + (!this.Caption.IsNullOrEmpty() ? " me-2" : string.Empty));
            }

            if (!this.Caption.IsNullOrEmpty())
            {
                this.InserirTexto(this.Caption);
            }

            if (!this.Link.IsNullOrEmpty())
            {
                this.AddAttribute("onclick", $"window.location.href='{this.Link}'");
            }

            foreach (var Attr in _AttrsBuffer)
            {
                this.AddAttribute(Attr);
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
