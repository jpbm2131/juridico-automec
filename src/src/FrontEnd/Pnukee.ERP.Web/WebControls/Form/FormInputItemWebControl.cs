using System.Text;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form;

public abstract class FormInputItemWebControl : WebControl, IAttributeContainer
{
    private readonly string _InputType;

    protected FormInputItemWebControl(string InputType)
    {
        _InputType = InputType;
    }
    protected readonly List<TagAttribute> _AttrsBuffer = new List<TagAttribute>();
    private WebControl _InputControl;

    public string Caption { get; set; }
    public string FormID { get; set; }
    public string ColLabelQuant { get; set; }
    public string ColTextQuant { get; set; }
    public string ValidatorNome { get; set; }
    public string Value { get; set; }
    public string Placeholder { get; set; }
    public bool Requerido { get; set; }
    public bool ReadOnly { get; set; }
    public bool DisableMarginBottom { get; set; }
    protected override void ContruirComponente()
    {
        var LblQuant = ObterColQuantClasses(this.ColLabelQuant);
        var TxtID = this.FormID.IsNullOrEmpty() ? Guid.NewGuid().ToString() : this.FormID;
        var InputQuant = ObterColQuantClasses(this.ColTextQuant);

        this.AddClass("row");
        if (!DisableMarginBottom)
        {
            this.AddClass("mb-3");
        }
        this.Append("label", $"{LblQuant} col-form-label", new TagAttribute("for", TxtID)).InserirTexto(this.Caption);

        var InputContainer = this.Append("div", InputQuant);
        var Input = ObterInput();
        Input.AddAttribute(new TagAttribute("id", TxtID));

        InputContainer.Controls.Add(Input);

        if (!this.ValidatorNome.IsNullOrEmpty())
        {
            Input.AddAttribute(new TagAttribute("data-validator", this.ValidatorNome));
        }


        if (!this.Placeholder.IsNullOrEmpty())
        {
            Input.AddAttribute(new TagAttribute("placeholder", this.Placeholder));
        }


        if (!this.Value.IsNullOrEmpty())
        {
            Input.AddAttribute(new TagAttribute("value", this.Value));
        }

        if (this.Requerido)
        {
            Input.AddAttribute(new TagAttribute("required", "required"));
        }

        if (this.ReadOnly)
        {
            Input.AddAttribute(new TagAttribute("readonly", "readonly"));
        }

        foreach (var Attr in _AttrsBuffer)
        {
            Input.AddAttribute(Attr);
        }

        if (this is IMaxLengthItem { MaxLength: > 0 } ML)
        {
            Input.AddAttribute("maxlength", ML.MaxLength.ToString());
        }
    }
    protected string ObterColQuantClasses(string Quant)
    {
        if (Quant.IsNullOrEmpty())
        {
            return "col";
        }


        if (Quant.IsNumeric())
        {
            return "col-" + Quant;
        }

        var Sizes = Quant.Split("-");

        //                                       1366   FHD
        string[] Szs = { "xs", "sm", "md", "lg", "xl", "xxl" };

        var SB = new StringBuilder();

        var SzsArray = Szs.Reverse().Take(Sizes.Length).Reverse().ToArray();

        var Idx = 0;

        foreach (var Sz in Sizes)
        {
            SB.Append("col-" + SzsArray[Idx] + "-" + Sz + "".Space(1));
            Idx++;
        }

        return SB.ToString();

    }
    protected virtual WebControl ObterInput()
    {
        return _InputControl ??= new WebControl("input", "form-control", new[] {
            new TagAttribute("type", _InputType)
        });
    }


    public void SetAttribute(string Nome, string Value)
    {
        this.SetAttribute(new TagAttribute(Nome, Value));
    }

    public void SetAttribute(TagAttribute Attribute)
    {
        _AttrsBuffer.Add(Attribute);
    }
}