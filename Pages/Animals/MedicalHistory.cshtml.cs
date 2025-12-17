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

        public Animal Animal { get; set; }
        public IList<Consultation> Consultations { get; set; }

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


