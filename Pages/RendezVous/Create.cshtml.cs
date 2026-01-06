using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rv = Clinique_VeterinaireApp.Data.Models.RendezVous;
namespace Clinique_VeterinaireApp.Pages.RendezVous
{
    [Authorize(Roles = "Administrateur,Receptionniste")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Rv RendezVous { get; set; } = new();

        public SelectList AnimauxSelectList { get; set; }
        public SelectList VeterinairesSelectList { get; set; }

        // 🔹 GET
        public async Task<IActionResult> OnGetAsync()
        {
            var animaux = await _context.Animals.Include(a => a.Proprietaire).ToListAsync();
            AnimauxSelectList = new SelectList(animaux, "Id", "Nom");

            var users = _userManager.Users.ToList();
            var vets = new List<ApplicationUser>();

            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Vétérinaire") ||
                    await _userManager.IsInRoleAsync(user, "Assistant"))
                    vets.Add(user);
            }

            VeterinairesSelectList = new SelectList(vets, "Id", "UserName");

            return Page();
        }

        // 🔹 POST
        public string ErrorMessage { get; set; }  // 🔹 pour envoyer l'erreur à la page

        public async Task<IActionResult> OnPostAsync()
        {
            RendezVous.ReceptionnisteId =
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // 🔥 LIGNE CLÉ — OBLIGATOIRE
            ModelState.Remove("RendezVous.ReceptionnisteId");

            if (!ModelState.IsValid)
            {
                // DEBUG RÉEL
                foreach (var error in ModelState)
                {
                    foreach (var subError in error.Value.Errors)
                    {
                        Console.WriteLine($"❌ {error.Key}: {subError.ErrorMessage}");
                    }
                }

                TempData["Error"] = "Le formulaire contient des erreurs.";
                return Page();
            }

            _context.RendezVous.Add(RendezVous);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Rendez-vous créé avec succès";
            return RedirectToPage("./Index");
        }
    }
    }


