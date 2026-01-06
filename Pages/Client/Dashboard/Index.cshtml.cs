using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Rv = Clinique_VeterinaireApp.Data.Models.RendezVous;

namespace Clinique_VeterinaireApp.Pages.Client.Dashboard
{
    [Authorize(Roles = "Client,Administrateur")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Animal> MesAnimaux { get; set; }
        public IList<Rv> MesRendezVous { get; set; }
        public IList<Consultation> MonHistorique { get; set; }

        public async Task OnGetAsync()
        {
            
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            
            MesAnimaux = await _context.Animals
                .Include(a => a.Proprietaire)
                .Where(a => a.Proprietaire.Id.ToString() == userId)
                .ToListAsync();

            MesRendezVous = await _context.RendezVous
                .Include(r => r.Animal)
                .Include(r => r.Veterinaire)
                .Where(r => r.Animal.Proprietaire.Id.ToString() == userId)
                .ToListAsync();

            MonHistorique = await _context.Consultations
                .Include(c => c.Animal)
                .Where(c => c.Animal.Proprietaire.Id.ToString() == userId)
                .ToListAsync();
        }
    }
}

