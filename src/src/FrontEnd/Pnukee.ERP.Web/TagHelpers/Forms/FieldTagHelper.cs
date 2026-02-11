namespace Pnukee.ERP.Web.TagHelpers;

public abstract class FieldTagHelper : TagHelperBase
{
    public FieldTagHelper()
    {
        ColLabelQuant = "3-2";
    }

    public string Caption { get; set; }
    public string FormID { get; set; }
    public string ColLabelQuant { get; set; }
    public string ColTextQuant { get; set; }
    public string ValidatorNome { get; set; }
    public string Value { get; set; }
    public string Placeholder { get; set; }
    public bool DisableMarginBottom { get; set; }
}