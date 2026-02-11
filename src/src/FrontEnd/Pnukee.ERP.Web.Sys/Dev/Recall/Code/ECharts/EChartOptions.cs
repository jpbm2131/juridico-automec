using Newtonsoft.Json;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code.ECharts
{
    public class EChartOptions
    {
        private EChartToolTip _Tooltip;

        public EChartOptions(EChartSeries[] Series)
        {
            series = Series;
        }

        public EChartOptions(EChartSeries Serie) : this(new[] { Serie })
        {
        }


        public EChartSeries[] series { get; }
        public EChartTitle title { get; set; }
        public string Serialize()
        {
            return JsonConvert.SerializeObject(this, new EChartSeriesTipoEnumConverter());
        }

        public bool ShowTooltip
        {
            get => new EChartToolTip().show;
            set => this.ShowTooltip = value;
        }

        public EChartToolTip tooltip
        {
            get => _Tooltip ??= new EChartToolTip();
            set => _Tooltip = value;
        }
    }
}
