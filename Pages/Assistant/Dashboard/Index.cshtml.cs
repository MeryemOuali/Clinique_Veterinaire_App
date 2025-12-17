using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinique_VeterinaireApp.Pages.Assistant.Dashboard
{
    [Authorize(Roles = "Assistant,Administrateur")]
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}


