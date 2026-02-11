namespace Pnukee.ERP.Web.WebControls;

public class TableRow<T> : WebControl where T : IColuna
{
    public IColuna[] Colunas { get; }

    public TableRow(params IColuna[] Colunas) : base("tr")
    {
        this.Colunas = Colunas;
        foreach (var ColunaItem in Colunas)
        {
            this.Controls.Add((WebControl)ColunaItem);
        }
    }
}