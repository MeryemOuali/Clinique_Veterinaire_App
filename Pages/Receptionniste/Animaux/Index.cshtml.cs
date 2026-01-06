using Clinique_VeterinaireApp.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace Clinique_VeterinaireApp.Pages.Receptionniste.Animaux
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Animal> Animaux { get; set; }

        public async Task OnGetAsync()
        {
            Animaux = await _context.Animals
                .Include(a => a.Proprietaire)
                .ToListAsync();
        }
    }
}

