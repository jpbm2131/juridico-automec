namespace Pnukee.ERP.Web.WebControls.Searcher;

public class SearchOptionsWebControl : WebControl
{
    /*
     
    <div class="dropdown-menu w-100 p-3">
    <div class="d-flex align-items-center mb-3">
        <h6 class="mb-0">Search options</h6>
        <a href="#" class="text-body rounded-pill ms-auto">
            <i class="ph-clock-counter-clockwise"></i>
        </a>
    </div>

    <div class="mb-3">
        <label class="d-block form-label">Category</label>
        <label class="form-check form-check-inline">
            <input type="checkbox" class="form-check-input" checked="">
            <span class="form-check-label">Invoices</span>
        </label>
        <label class="form-check form-check-inline">
            <input type="checkbox" class="form-check-input">
            <span class="form-check-label">Files</span>
        </label>
        <label class="form-check form-check-inline">
            <input type="checkbox" class="form-check-input">
            <span class="form-check-label">Users</span>
        </label>
    </div>

    <div class="mb-3">
        <label class="form-label">Addition</label>
        <div class="input-group">
            <select class="form-select w-auto flex-grow-0">
                <option value="1" selected="">has</option>
                <option value="2">has not</option>
            </select>
            <input type="text" class="form-control" placeholder="Enter the word(s)">
        </div>
    </div>

    <div class="mb-3">
        <label class="form-label">Status</label>
        <div class="input-group">
            <select class="form-select w-auto flex-grow-0">
                <option value="1" selected="">is</option>
                <option value="2">is not</option>
            </select>
            <select class="form-select">
                <option value="1" selected="">Active</option>
                <option value="2">Inactive</option>
                <option value="3">New</option>
                <option value="4">Expired</option>
                <option value="5">Pending</option>
            </select>
        </div>
    </div>

    <div class="d-flex">
        <button type="button" class="btn btn-light">Reset</button>

        <div class="ms-auto">
            <button type="button" class="btn btn-light">Cancel</button>
            <button type="button" class="btn btn-primary ms-2">Apply</button>
        </div>
    </div>

     */
    protected override void ContruirComponente()
    {
        this.AddClass("dropdown-menu w-100 p-3");
        this.AddAttribute(new TagAttribute("data-color-theme", "ligh"));

    }
}