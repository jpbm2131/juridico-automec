namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code.ECharts
{
    public class EChartTitle
    {
        public EChartTitle(string Text)
        {
            text = Text;
        }
        public string text { get; }
        public string subtext { get; set; }
        public string left => "center";
    }
}
