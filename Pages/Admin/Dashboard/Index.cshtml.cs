using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinique_VeterinaireApp.Pages.Admin
{
    [Authorize(Roles = "Administrateur")]
    public class DashboardModel : PageModel
    {
        public void OnGet() { }
    }
}

