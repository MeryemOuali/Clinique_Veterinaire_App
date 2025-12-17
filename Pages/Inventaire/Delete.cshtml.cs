using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinique_VeterinaireApp.Pages.Inventaire
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public InventaireItem Item { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Item = await _context.Inventaire.FindAsync(id);
            if (Item == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var item = await _context.Inventaire.FindAsync(id);
            if (item != null)
            {
                _context.Inventaire.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}

