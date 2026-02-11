using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form;

public class FormDataItemWebControl : FormInputItemWebControl
{
    #region Implementation of IAttributeContainer

    #endregion

    public FormDataItemWebControl() : base("date")
    {
    }

    protected override void ContruirComponente()
    {
        base.ContruirComponente();

        if (!Min.isNullDate())
        {
            this.ObterInput().AddAttribute("min", this.DateFormat(this.Min.SomenteData()));
        }

        if (!Max.isNullDate())
        {
            this.ObterInput().AddAttribute("max", this.DateFormat(this.Max.SomenteData()));
        }


    }

    private string DateFormat(DateTime SomenteData)
    {
        return SomenteData.ToString("yyyy-MM-dd");
    }


    public DateTime Min { get; set; }
    public DateTime Max { get; set; }
}