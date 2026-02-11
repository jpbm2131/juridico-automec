using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Headers
{
    public class SimpleHeaderWebControl : WebControl, ISimpleHeaderParams
    {
        private string _BroadCrumb;

        public string Titulo { get; set; }

        public string BroadCrumb
        {
            get => _BroadCrumb;
            set
            {
                _BroadCrumb = value;
                if (_BroadCrumb.IsNullOrEmpty())
                {
                    return;
                }

                if (_BroadCrumb.StartsWith("/"))
                {
                    _BroadCrumb = _BroadCrumb.Substring(1);
                }

                if (_BroadCrumb.EndsWith("/"))
                {
                    _BroadCrumb = _BroadCrumb.InverseRemove(0);
                }

            }
        }

        public string IconClass { get; set; }
        public string HelpLink { get; set; }

        public SimpleHeaderWebControl(string Titulo)
        {
            this.Titulo = Titulo;
        }

        public SimpleHeaderWebControl(ISimpleHeaderParams Params)
        {
            this.Titulo = Params.Titulo;
            this.BroadCrumb = Params.BroadCrumb;
            this.IconClass = Params.IconClass;
            this.HelpLink = Params.HelpLink;
        }
        protected override void ContruirComponente()
        {
            this.AddClass("page-header page-header-light");

            var SubContainer = this.Append("div", "page-header page-header-light shadow");
            CriarHeaderAreaTitulo(SubContainer, null);
            CriarBroadCrumbArea(SubContainer);
        }

        private protected virtual void CriarBroadCrumbArea(WebControl Container)
        {
            if (BroadCrumb.IsNullOrEmpty() && HelpLink.IsNullOrEmpty())
            {
                return;
            }

            var SubContainer = Container.Append("div", "page-header-content d-lg-flex border-top");


            this.CriarBroadcrumb(SubContainer);
            this.CriarBroadcrumbSubElements(SubContainer);

        }

        private void CriarBroadcrumbSubElements(WebControl Container)
        {
            if (HelpLink.IsNullOrEmpty())
            {
                return;
            }

            var Div = Container.Append("div", "d-lg-block ms-lg-auto collapse");
            Div.ID = "BroadCrumElements";

            var DivHelp = Div.Append("div", "d-lg-flex mb-2 mb-lg-0");

            var LinkHelp = DivHelp.Append(
                "a",
                "d-flex align-items-center text-body py-2",
                new[]
                {
                    new TagAttribute("href", HelpLink),
                    new TagAttribute("target", "blank")
                });

            LinkHelp.Append("i", "ph-lifebuoy me-2");
            LinkHelp.InserirTexto("Ajuda");

        }

        private void CriarBroadcrumb(WebControl Container)
        {
            var BroadContainer = Container.Append("div", "d-flex");

            if (BroadCrumb.IsNullOrEmpty())
            {
                return;
            }
            var BroadCrumbs = ParseBroadcrumb();

            if (BroadCrumbs.Length == 0)
            {
                return;
            }

            var Div = BroadContainer.Append("div", "breadcrumb py-2");
            Div.Append("a", "breadcrumb-item", new TagAttribute("href", "/")).Append("i", "ph-house");


            foreach (var BroadCrumbItem in BroadCrumbs)
            {
                Div.Append("span", "breadcrumb-item").InserirTexto(BroadCrumbItem);
            }

            //Responsivo
            if (!HelpLink.IsNullOrEmpty())
            {
                Container.Append(
                    "a",
                    "btn btn-light align-self-center d-lg-none border-transparent rounded-pill p-0 ms-auto collapsed",
                    new TagAttribute("href", "#BroadCrumElements"))
                    .Append("i", "ph-caret-down collapsible-indicator ph-sm m/-1");
            }

        }

        private string[] ParseBroadcrumb()
        {


            return BroadCrumb.Split("/");


        }

        private protected virtual void CriarHeaderAreaTitulo(WebControl Container, WebControl ExtensaoControl)
        {
            var SubContainer = Container.Append("div", "page-header-content d-lg-flex");
            var H4 = SubContainer.Append("div", "d-flex").Append("h4", "page-title mb-0");

            if (!this.IconClass.IsNullOrEmpty())
            {
                H4.Append("i", this.IconClass + " me-2");
            }

            H4.InserirTexto(this.Titulo);

            if (ExtensaoControl is not null)
            {
                SubContainer.Append("div", "my-auto ms-auto").Controls.Add(ExtensaoControl);
            }


        }
    }
}
