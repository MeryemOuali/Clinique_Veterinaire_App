using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rv = Clinique_VeterinaireApp.Data.Models.RendezVous;

namespace Clinique_VeterinaireApp.Pages.RendezVous
{
    [Authorize(Roles = "Administrateur,Receptionniste,Assistant,Client")]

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
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                RendezVousList = new List<Rv>();
                return;
            }

            // 🔹 récupération brute pour debug
            RendezVousList = await _context.RendezVous
                .Include(r => r.Animal)
                    .ThenInclude(a => a.Proprietaire)
                .Include(r => r.Veterinaire)
                .Include(r => r.Receptionniste)
                .ToListAsync();

            // 🔹 debug temporaire
            foreach (var rv in RendezVousList)
            {
                Console.WriteLine($"RendezVous {rv.Id}: Animal={rv.Animal?.Nom}, Proprio={rv.Animal?.Proprietaire?.NomComplet}, Vet={rv.Veterinaire?.UserName}, Recep={rv.Receptionniste?.UserName}");
            }

            // Filtrer côté client seulement si rôle = Client
            if (User.IsInRole("Client"))
            {
                RendezVousList = RendezVousList
                    .Where(r => r.Animal?.Proprietaire?.UserId == userId)
                    .ToList();
            }
        }
    }
    
}

