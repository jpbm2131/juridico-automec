namespace Pnukee.ERP.Web.WebControls.Form
{
    public abstract class InputWebControl : WebControl
    {
        public InputWebControl(WebControlInputTipos Tipo) : base("input")
        {
            AddAttribute("type", Tipo.ToString().ToLower().Replace("_", "-"));
        }

        public InputWebControl(WebControlInputTipos Tipo, string cssClass = null, TagAttribute Attribute = default) : base("input", cssClass, Attribute)
        {
            AddAttribute("type", Tipo.ToString().ToLower().Replace("_", "-"));
        }

        public InputWebControl(WebControlInputTipos Tipo, string cssClass = null, IEnumerable<TagAttribute> Attributes = null) : base("input", cssClass, Attributes)
        {
            AddAttribute("type", Tipo.ToString().ToLower().Replace("_", "-"));
        }

        public InputWebControl(WebControlInputTipos Tipo, string cssClass) : base("input", cssClass)
        {
            AddAttribute("type", Tipo.ToString().ToLower().Replace("_", "-"));
        }
    }
}
