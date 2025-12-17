using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Consultations
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Consultation Consultation { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Consultation = await _context.Consultations
                .Include(c => c.Animal)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (Consultation == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var consultation = await _context.Consultations.FindAsync(Consultation.Id);

            if (consultation == null)
                return NotFound();

            int animalId = consultation.AnimalId;

            _context.Consultations.Remove(consultation);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Animals/MedicalHistory", new { id = animalId });
        }
    }
}

