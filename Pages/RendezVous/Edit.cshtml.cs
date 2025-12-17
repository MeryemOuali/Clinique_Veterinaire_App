using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rv = Clinique_VeterinaireApp.Data.Models.RendezVous;

namespace Clinique_VeterinaireApp.Pages.RendezVous
{
    [Authorize(Roles = "Administrateur,Receptionniste")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EditModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Rv RendezVous { get; set; }

        public IList<Animal> Animaux { get; set; }
        public IList<ApplicationUser> Veterinaires { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Récupérer le rendez-vous
            RendezVous = await _context.Set<Rv>()
                .Include(r => r.Animal)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (RendezVous == null)
                return NotFound();

            // Liste des animaux pour le dropdown
            Animaux = await _context.Animals
                .Include(a => a.Proprietaire)
                .ToListAsync();

            // Liste des vétérinaires pour le dropdown
            Veterinaires = new List<ApplicationUser>();
            var users = _userManager.Users.ToList();
            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Vétérinaire") ||
                    await _userManager.IsInRoleAsync(user, "Assistant"))
                {
                    Veterinaires.Add(user);
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Attach(RendezVous).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RendezVousExists(RendezVous.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("/RendezVous/Index");
        }

        private bool RendezVousExists(int id)
        {
            return _context.Set<Rv>().Any(e => e.Id == id);
        }
    }
}
