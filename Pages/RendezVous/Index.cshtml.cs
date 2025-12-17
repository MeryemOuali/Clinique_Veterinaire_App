using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rv = Clinique_VeterinaireApp.Data.Models.RendezVous;

namespace Clinique_VeterinaireApp.Pages.RendezVous
{
    [Authorize(Roles = "Administrateur,Receptionniste,Assistant")]

    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Rv> RendezVousList { get; set; }

        public async Task OnGetAsync()
        {
            RendezVousList = await _context.RendezVous
                .Include(r => r.Animal)
                .Include(r => r.Veterinaire)
                .Include(r => r.Receptionniste)
                .ToListAsync();
        }
    }
}

