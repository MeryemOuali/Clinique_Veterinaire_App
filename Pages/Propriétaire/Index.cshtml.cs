using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Proprietaires
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Proprietaire> Proprietaires { get; set; }

        public async Task OnGetAsync()
        {
            Proprietaires = await _context.Proprietaires.ToListAsync();
        }
    }
}
