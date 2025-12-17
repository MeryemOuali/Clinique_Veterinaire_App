using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinique_VeterinaireApp.Pages.Consultations
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Consultation Consultation { get; set; }

        public int AnimalId { get; set; }

        public void OnGet(int animalId)
        {
            AnimalId = animalId;
            Consultation = new Consultation
            {
                AnimalId = animalId,
                DateConsultation = DateTime.Today
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Consultation.AssistantId = _userManager.GetUserId(User);
            _context.Consultations.Add(Consultation);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Animals/MedicalHistory", new { id = Consultation.AnimalId });
        }
    }
}
