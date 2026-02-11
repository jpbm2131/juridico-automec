namespace Pnukee.ERP.Web.WebControls;

public class THeader : WebControl
{
    public TableHeaderRow Row { get; }

    public THeader(TableHeaderRow Row) : base("thead")
    {

        this.Row = Row;
        this.Controls.Add(Row);
    }
}