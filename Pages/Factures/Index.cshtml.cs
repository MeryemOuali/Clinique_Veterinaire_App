using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Factures
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Facture> Factures { get; set; }

        public async Task OnGetAsync()
        {
            Factures = await _context.Factures
                .Include(f => f.Client)
                .ToListAsync();
        }
    }
}

