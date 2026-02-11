namespace Pnukee.ERP.Web.WebControls.Searcher
{
    public class SearcherWebControl : WebControl
    {
        protected override void ContruirComponente()
        {
            this.AddClass("navbar-search flex-fill position-relative mt-2 mt-lg-0 mx-lg-3");

            var Container = this.Append("div", "form-control-feedback form-control-feedback-start flex-grow-1", new[]
            {
                new TagAttribute("data-color-theme", "dark")
            });

            this.CriarInput(Container);
            Container.Controls.Add(new SugestoesWebControl());
            this.CriarIconOpts(Container);
            Container.Controls.Add(new SearchOptionsWebControl());

        }

        private void CriarIconOpts(WebControl Container)
        {

            Container.Append("div", "navbar-nav-link align-items-center justify-content-center w-40px h-32px rounded-pill position-absolute end-0 top-50 translate-middle-y p-0 me-1", new[]
            {
                new TagAttribute("href", "#"),
                new TagAttribute("data-bs-toggle", "dropdown"),
                new TagAttribute("data-bs-auto-close", "outside"),
                new TagAttribute("aria-expanded", "false"),
            }).Append("i", "ph-faders-horizontal");


        }

        private void CriarInput(WebControl Container)
        {

            var Input = Container.Append("input", "form-control bg-transparent rounded-pill", new[]
            {
                new TagAttribute("type", "text"),
                new TagAttribute("placeholder", "Pesquisar"),
                new TagAttribute("data-bs-toggle", "dropdown"),
                new TagAttribute("aria-expanded", "false"),
            });

            Container.Append("div", "form-control-feedback-icon").Append("i", "ph-magnifying-glass");

        }

    }
}
