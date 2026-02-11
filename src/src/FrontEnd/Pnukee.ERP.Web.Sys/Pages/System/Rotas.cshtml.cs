using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Pnukee.ERP.Web.Sys.Pages.System
{
    public class RotasModel : PageModel
    {
        private readonly IActionDescriptorCollectionProvider _Provider;

        public RotasModel(IActionDescriptorCollectionProvider provider)
        {
            _Provider = provider;
        }
        public void OnGet()
        {
            var urls = _Provider.ActionDescriptors.Items
                .Select(descriptor => '/' + string.Join('/', descriptor.RouteValues.Values
                    .Where(v => v != null)
                    .Select(c => c.ToLower())
                    .Reverse()))
                .Distinct()
                .ToArray();

            this.Urls = string.Join("<br>", urls);
        }

        public string Urls { get; set; }
    }
}
