using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Clinique_VeterinaireApp.Pages.Animals
{
    [Authorize(Roles = "Administrateur,Assistant,Client")]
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



