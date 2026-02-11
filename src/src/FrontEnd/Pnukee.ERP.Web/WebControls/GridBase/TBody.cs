namespace Pnukee.ERP.Web.WebControls;

public class TBody : WebControl
{
    public TR[] Rows { get; }

    public TBody(IEnumerable<TR> Rows) : base("tbody")
    {
        this.Rows = Rows.ToArray();

        foreach (var RowItem in Rows)
        {
            this.Controls.Add(RowItem);
        }
    }

    public static List<TR> CriarBuffer() => new List<TR>();
}