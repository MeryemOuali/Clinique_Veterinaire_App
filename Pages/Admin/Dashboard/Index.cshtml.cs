using Clinique_VeterinaireApp.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // 📊 Statistiques à afficher dans les cartes
        public int TotalConsultations { get; set; }
        public int TotalAnimaux { get; set; }
        public int TotalRendezVous { get; set; }
        public int TotalProprietaires { get; set; }
        public int TotalFactures { get; set; }
        public int TotalInventaire { get; set; }

        public async Task OnGetAsync()
        {
            TotalConsultations = await _context.Consultations.CountAsync();
            TotalAnimaux = await _context.Animals.CountAsync();
            TotalRendezVous = await _context.RendezVous.CountAsync();
            TotalProprietaires = await _context.Proprietaires.CountAsync();
            TotalFactures = await _context.Factures.CountAsync();
            TotalInventaire = await _context.Inventaire.CountAsync();
        }
    }
}