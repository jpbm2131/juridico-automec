namespace Pnukee.ERP.Web.WebControls.Searcher;

public class SugestoesWebControl : WebControl
{

    /*
     
    <div class="dropdown-menu w-100" data-color-theme="light">
        <button type="button" class="dropdown-item">
            <div class="text-center w-32px me-3">
                <i class="ph-magnifying-glass"></i>
            </div>
            <span>Search <span class="fw-bold">"in"</span> everywhere</span>
        </button>

        <div class="dropdown-divider"></div>

        <div class="dropdown-menu-scrollable-lg">
            <div class="dropdown-header">
                Contacts
                <a href="#" class="float-end">
                    See all
                    <i class="ph-arrow-circle-right ms-1"></i>
                </a>
            </div>

            <div class="dropdown-item cursor-pointer">
                <div class="me-3">
                    <img src="../../../assets/images/demo/users/face3.jpg" class="w-32px h-32px rounded-pill" alt="">
                </div>

                <div class="d-flex flex-column flex-grow-1">
                    <div class="fw-semibold">Christ<mark>in</mark>e Johnson</div>
                    <span class="fs-sm text-muted">c.johnson@awesomecorp.com</span>
                </div>

                <div class="d-inline-flex">
                    <a href="#" class="text-body ms-2">
                        <i class="ph-user-circle"></i>
                    </a>
                </div>
            </div>

            <div class="dropdown-item cursor-pointer">
                <div class="me-3">
                    <img src="../../../assets/images/demo/users/face24.jpg" class="w-32px h-32px rounded-pill" alt="">
                </div>

                <div class="d-flex flex-column flex-grow-1">
                    <div class="fw-semibold">Cl<mark>in</mark>ton Sparks</div>
                    <span class="fs-sm text-muted">c.sparks@awesomecorp.com</span>
                </div>

                <div class="d-inline-flex">
                    <a href="#" class="text-body ms-2">
                        <i class="ph-user-circle"></i>
                    </a>
                </div>
            </div>

            <div class="dropdown-divider"></div>

            <div class="dropdown-header">
                Clients
                <a href="#" class="float-end">
                    See all
                    <i class="ph-arrow-circle-right ms-1"></i>
                </a>
            </div>

            <div class="dropdown-item cursor-pointer">
                <div class="me-3">
                    <img src="../../../assets/images/brands/adobe.svg" class="w-32px h-32px rounded-pill" alt="">
                </div>

                <div class="d-flex flex-column flex-grow-1">
                    <div class="fw-semibold">Adobe <mark>In</mark>c.</div>
                    <span class="fs-sm text-muted">Enterprise license</span>
                </div>

                <div class="d-inline-flex">
                    <a href="#" class="text-body ms-2">
                        <i class="ph-briefcase"></i>
                    </a>
                </div>
            </div>

            <div class="dropdown-item cursor-pointer">
                <div class="me-3">
                    <img src="../../../assets/images/brands/holiday-inn.svg" class="w-32px h-32px rounded-pill" alt="">
                </div>

                <div class="d-flex flex-column flex-grow-1">
                    <div class="fw-semibold">Holiday-<mark>In</mark>n</div>
                    <span class="fs-sm text-muted">On-premise license</span>
                </div>

                <div class="d-inline-flex">
                    <a href="#" class="text-body ms-2">
                        <i class="ph-briefcase"></i>
                    </a>
                </div>
            </div>

            <div class="dropdown-item cursor-pointer">
                <div class="me-3">
                    <img src="../../../assets/images/brands/ing.svg" class="w-32px h-32px rounded-pill" alt="">
                </div>

                <div class="d-flex flex-column flex-grow-1">
                    <div class="fw-semibold"><mark>IN</mark>G Group</div>
                    <span class="fs-sm text-muted">Perpetual license</span>
                </div>

                <div class="d-inline-flex">
                    <a href="#" class="text-body ms-2">
                        <i class="ph-briefcase"></i>
                    </a>
                </div>
            </div>
        </div>
    </div>
</div>

     */
    protected override void ContruirComponente()
    {
        this.AddClass("dropdown-menu w-100");
        this.AddAttribute(new TagAttribute("data-color-theme", "light"));
    }
}