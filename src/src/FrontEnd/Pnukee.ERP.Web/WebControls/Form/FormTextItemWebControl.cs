namespace Pnukee.ERP.Web.WebControls.Form
{
    public class FormTextItemWebControl : FormInputItemWebControl, IMaxLengthItem
    {
        #region Implementation of IAttributeContainer

        #endregion

        public FormTextItemWebControl() : base("text")
        {
        }

        public int MaxLength { get; set; }


        #region Overrides of FormInputItemWebControl


        #endregion
    }
}
