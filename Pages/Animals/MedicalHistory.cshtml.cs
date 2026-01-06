using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Animals
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class MedicalHistoryModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MedicalHistoryModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Propriété pour afficher l'animal
        public Animal Animal { get; set; }

        // Liste des consultations existantes
        public IList<Consultation> Consultations { get; set; }

        // 🔹 Propriété pour lier le formulaire d'ajout de consultation
        [BindProperty]
        public Consultation NewConsultation { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Animal = await _context.Animals
                .Include(a => a.Proprietaire)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (Animal == null)
                return NotFound();

            Consultations = await _context.Consultations
                .Include(c => c.Assistant)
                .Where(c => c.AnimalId == id)
                .OrderByDescending(c => c.DateConsultation)
                .ToListAsync();

            return Page();
        }
    
}
}


