using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Proprietaires
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Proprietaire Proprietaire { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Proprietaire = await _context.Proprietaires.FirstOrDefaultAsync(p => p.Id == id);

            if (Proprietaire == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Proprietaire = await _context.Proprietaires.FindAsync(id);

            if (Proprietaire != null)
            {
                _context.Proprietaires.Remove(Proprietaire);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
