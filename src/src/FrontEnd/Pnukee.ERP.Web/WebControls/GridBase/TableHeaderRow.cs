using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
    public class TableHeaderRow : TableRow<TH>
    {
        public TableHeaderRow(params TH[] Colunas) : base(Colunas)
        {
        }

        public static TableHeaderRow Gerar(params string[] Captions)
        {

            var ColTHs = new List<TH>();

            foreach (var Caption in Captions)
            {
                if (Caption.IsNullOrEmpty())
                {
                    ColTHs.Add(TH.Vazia);
                } else
                {
                    ColTHs.Add(new TH(Caption));
                }
            }

            return new TableHeaderRow(ColTHs.ToArray());

        }
    }
}
