using System.Collections.Generic;
using System.Linq;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code.ECharts
{
    public class EChartDataItem
    {
        public EChartDataItem(string Name, decimal Value)
        {
            name = Name;
            value = Value;
        }

        public EChartDataItem(string Name, decimal Value, IEnumerable<EChartDataItem> Data)
        {
            name = Name;
            value = Value;
            this.children = Data.ToArray();
        }

        public string name { get; set; }
        public decimal value { get; set; }
        public EChartDataItem[] children { get; }
        public int RegistroID { get; set; }
    }
}