using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rv = Clinique_VeterinaireApp.Data.Models.RendezVous;
namespace Clinique_VeterinaireApp.Pages.RendezVous
{
    [Authorize(Roles = "Administrateur,Receptionniste")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Rv RendezVous { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            RendezVous = await _context.RendezVous
                .Include(r => r.Animal)
                .Include(r => r.Veterinaire)
                .Include(r => r.Receptionniste)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (RendezVous == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var rendezVous = await _context.RendezVous.FindAsync(id);
            if (rendezVous != null)
            {
                _context.RendezVous.Remove(rendezVous);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/RendezVous/Index");
        }
    }
}
