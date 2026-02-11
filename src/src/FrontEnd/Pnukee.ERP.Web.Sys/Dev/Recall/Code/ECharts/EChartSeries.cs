using System.Collections.Generic;
using System.Linq;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code.ECharts
{
    public class EChartSeries
    {
        public EChartSeries(EChartsSerieTipo Type, IEnumerable<EChartDataItem> Dados)
        {
            type = Type;
            this.data = Dados.ToArray();
            visibleMin = 1;
        }

        public EChartDataItem[] data { get; }

        public EChartsSerieTipo type { get; }
        public int visibleMin { get; set; }
    }
}