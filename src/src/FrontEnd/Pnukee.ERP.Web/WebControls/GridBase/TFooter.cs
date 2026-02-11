namespace Pnukee.ERP.Web.WebControls;

public class TFooter : WebControl
{
    public TFooter(TableRow<TD>[] Rows) : base("tfoot")
    {
        foreach (var RowItem in Rows)
        {
            this.Controls.Add(RowItem);
        }
    }
    public TFooter(TableRow<TD> Row) : base("tfoot")
    {
        this.Controls.Add(Row);
    }
}