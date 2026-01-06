using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Pages.Consultations
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Consultation Consultation { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Consultation = await _context.Consultations
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (Consultation == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // 🔹 Récupérer la consultation existante
            var consultationFromDb = await _context.Consultations
                .FirstOrDefaultAsync(c => c.Id == Consultation.Id);

            if (consultationFromDb == null)
                return NotFound();

            // 🔹 Mettre à jour UNIQUEMENT les champs modifiables
            consultationFromDb.DateConsultation = Consultation.DateConsultation;
            consultationFromDb.Diagnostic = Consultation.Diagnostic;
            consultationFromDb.Traitement = Consultation.Traitement;

            // ⚠️ ON NE TOUCHE PAS :
            // consultationFromDb.AssistantId
            // consultationFromDb.AnimalId

            await _context.SaveChangesAsync();

            return RedirectToPage("/Animals/MedicalHistory",
                new { id = consultationFromDb.AnimalId });
        }
    }
}


