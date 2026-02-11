using System.Collections.Generic;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code.ECharts
{
    public class EChartTreeMapSeries : EChartSeries
    {
        public EChartTreeMapSeries(IEnumerable<EChartDataItem> Dados) : base(EChartsSerieTipo.TREEMAP, Dados)
        {
        }

        public int VisualMin { get; set; }
        public int VisualMax { get; set; }

        public ERPChartLabel label { get; set; }
        public int DrillDownLevel { get; set; }
        public int leafDepth => this.DrillDownLevel;
    }
}
