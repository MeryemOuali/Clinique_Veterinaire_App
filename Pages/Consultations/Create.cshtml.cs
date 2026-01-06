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

        // Pour recevoir l'ID de l'animal depuis la route
        [BindProperty(SupportsGet = true)]
        public int AnimalId { get; set; }

        public void OnGet(int animalId)
        {
            AnimalId = animalId;

            // Initialisation de la consultation
            Consultation = new Consultation
            {
                AnimalId = animalId,
                DateConsultation = DateTime.Now // date actuelle
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Vérifie que AnimalId est correct
            if (AnimalId <= 0)
            {
                ModelState.AddModelError("", "AnimalId est requis !");
                return Page();
            }

            Consultation.AnimalId = AnimalId;
            Consultation.DateConsultation = DateTime.Now;

            // ⚡ Vérifie que l'utilisateur est connecté
            var assistantId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(assistantId))
            {
                ModelState.AddModelError("", "Vous devez être connecté pour ajouter une consultation !");
                return Page();
            }

            Consultation.AssistantId = assistantId;

            _context.Consultations.Add(Consultation);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Animals/MedicalHistory", new { id = AnimalId });
        }

    }
}
