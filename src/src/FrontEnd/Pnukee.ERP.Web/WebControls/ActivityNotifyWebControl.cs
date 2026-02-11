using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{

    public class ActivityNotifyWebControl : WebControl
    {
        public ActivityNotifyWebControl() : base("li")
        {
            AddClass("nav-item");
            this.ID = "ActivityMonitorIcon";
        }
        protected override void ContruirComponente()
        {
            CriarLink();
            CriarJanelaNotificacao();
        }

        private void CriarJanelaNotificacao()
        {

            if (this.Activities.SafeCount() > 0) return;
            CriarWinHeader();
            CriarWinBody();
            CriarWinFooter();
        }

        private void CriarWinFooter()
        {

        }

        private void CriarWinBody()
        {

        }

        private void CriarWinHeader()
        {

        }

        private void CriarLink()
        {

            var A = this.Append("a", "navbar-nav-link navbar-nav-link-icon rounded js-act-mon-icon",
                new[] {
                new TagAttribute("href", "#"),
                new TagAttribute("data-bs-toggle", "dropdown"),
                new TagAttribute("data-bs-auto-close", "outside"),
                new TagAttribute("aria-expanded", "false"),
            });

            A.Append("i", "ph-bell");

            if (this.Activities.SafeCount() > 0)
            {
                A.Append("span", "badge bg-danger position-absolute top-0 end-0 translate-middle-top zindex-1 rounded-pill mt-1 me-1 js-actmonitor-badge").InserirTexto(this.Activities.Length.ToString());
            }

        }

        public object[] Activities { get; set; }
    }
}
