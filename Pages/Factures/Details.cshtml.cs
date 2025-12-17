using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Factures
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Facture Facture { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Facture = await _context.Factures
                .Include(f => f.Client)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (Facture == null)
                return NotFound();

            return Page();
        }
    }
}

