using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinique_VeterinaireApp.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            // ❌ Utilisateur non connecté
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            // ✅ Redirection selon le rôle
            if (User.IsInRole("Administrateur"))
                return RedirectToPage("/Admin/Dashboard/Index");

            if (User.IsInRole("Assistant"))
                return RedirectToPage("/Assistant/Dashboard");

            if (User.IsInRole("Receptionniste"))
                return RedirectToPage("/Reception/Dashboard");

            // Par défaut : Client
            return RedirectToPage("/Client/Dashboard");
        }
    }
}

