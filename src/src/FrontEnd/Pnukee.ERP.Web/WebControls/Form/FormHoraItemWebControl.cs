using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form;

public class FormHoraItemWebControl : FormInputItemWebControl
{
    #region Implementation of IAttributeContainer

    #endregion

    public FormHoraItemWebControl() : base("time")
    {
    }

    protected override void ContruirComponente()
    {
        base.ContruirComponente();

        if (!Min.isNullDate())
        {
            this.ObterInput().AddAttribute("min", this.TimeFormat(this.Min.SomenteData()));
        }

        if (!Max.isNullDate())
        {
            this.ObterInput().AddAttribute("max", this.TimeFormat(this.Max.SomenteData()));
        }


    }

    private string TimeFormat(DateTime SomenteData)
    {
        return SomenteData.ToString("HH:mm");
    }


    public DateTime Min { get; set; }
    public DateTime Max { get; set; }
}