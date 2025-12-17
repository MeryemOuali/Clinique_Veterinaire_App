using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Factures
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Facture Facture { get; set; }

        public SelectList ClientsSelectList { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Facture = await _context.Factures.FindAsync(id);
            if (Facture == null) return NotFound();

            ClientsSelectList = new SelectList(_context.Users, "Id", "UserName");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Attach(Facture).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Factures.Any(f => f.Id == Facture.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("/Factures/Index");
        }
    }
}
