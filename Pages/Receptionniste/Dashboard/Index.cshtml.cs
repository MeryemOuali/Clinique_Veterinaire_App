using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinique_VeterinaireApp.Pages.Receptionniste
{
    [Authorize(Roles = "Receptionniste,Administrateur")]
    public class DashboardModel : PageModel
    {
        public void OnGet()
        {
            // Ici, tu peux ajouter des données si nécessaire pour le dashboard
        }
    }
}
