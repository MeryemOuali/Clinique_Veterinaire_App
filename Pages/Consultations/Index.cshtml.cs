using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Consultations
{
    [Authorize(Roles = "Administrateur,Assistant,Client")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Consultation> Consultations { get; set; }

        public async Task OnGetAsync()
        {
            Consultations = await _context.Consultations
                .Include(c => c.Animal)
                .Include(c => c.Animal.Proprietaire)
                .ToListAsync();
        }
    }
}
