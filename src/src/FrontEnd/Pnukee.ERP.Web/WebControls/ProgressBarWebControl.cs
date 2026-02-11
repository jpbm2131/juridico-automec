using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
    public class ProgressBarWebControl : WebControl
    {
        public ProgressBarWebControl(byte PercValue, string CorClass) : base("div", "c-progress-bar d-flex align-items-center")
        {
            this.PercValue = PercValue;
            this.CorClass = CorClass;
        }
        public string PreTexto { get; init; }
        public string PosTexto { get; init; }
        public byte PercValue { get; }
        public string CorClass { get; }
        public string ToolTip { get; set; }

        protected override void ContruirComponente()
        {

            if (!this.PreTexto.IsNullOrEmpty())
            {
                this.Append("div", "text-muted me-3").InserirTexto(this.PreTexto);
            }

            AdicionarProgress();


            if (!this.PosTexto.IsNullOrEmpty())
            {
                this.Append("div", "text-muted ms-3").InserirTexto(this.PosTexto);
            }

        }


        public string PercentualTextTemplate { get; set; }

        private void AdicionarProgress()
        {
            if (this.PercentualTextTemplate.IsNullOrEmpty())
            {
                CriarProgressoNormal();
            } else
            {
                CriarProgressComplexo();
            }

        }

        private void CriarProgressoNormal()
        {

            var CurrPercValue = (PercValue > 100) ? 100 : PercValue;

            var Title = ToolTip ?? (CurrPercValue.ToString() + "%");

            var Bar = this.Append("div", "progress w-100 wmin-sm-200 js-pbar", new[]
            {
                new TagAttribute("title", Title)

            });

            if (!this.AutoHeight)
            {
                Bar.AddAttribute(new TagAttribute("style", "height: 0.625rem;"));
            }
            Bar.Append("div", "progress-bar " + this.CorClass, new[]
            {
                new TagAttribute("style", $"width: {CurrPercValue}%;"),
                new TagAttribute("aria-valuenow", CurrPercValue.ToString()),
                new TagAttribute("aria-valuemin", "0"),
                new TagAttribute("aria-valuemax", "100"),
            });

        }

        private void CriarProgressComplexo()
        {

            this.AddClass("w-text");

            var CurrPercValue = (PercValue > 100) ? 100 : PercValue;

            var Title = ToolTip ?? (CurrPercValue.ToString() + "%");

            var Bar = this.Append("div", "progress w-100 wmin-sm-200 js-pbar", new[]
            {
                new TagAttribute("title", Title)

            });

            if (!this.AutoHeight)
            {
                Bar.AddAttribute(new TagAttribute("style", "height: 0.625rem;"));
            }

            Bar.Append("div", "mask-layer white-layr");
            Bar.Append("div", "mask-layer black-layer", new TagAttribute("style", "width:" + CurrPercValue + "%;"));


            Bar.Append("div", "progress-bar " + this.CorClass, new[]
            {
                new TagAttribute("aria-valuenow", CurrPercValue.ToString()),
                new TagAttribute("aria-valuemin", "0"),
                new TagAttribute("aria-valuemax", "100"),
            });

            var Template = PercentualTextTemplate;
            if (PercentualTextTemplate.Contains("{0}"))
            {
                Template = Template.Replace("{0}", CurrPercValue + "%");
            }

            Bar.Append("span", "pb-text").InserirTexto(Template);
            Bar.Append("div", "pb-bg-layer");
            Bar.Append("div", "pb-shadow-layer");

        }

        public bool AutoHeight { get; set; }
    }
}
