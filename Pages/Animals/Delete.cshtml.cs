using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace Clinique_VeterinaireApp.Pages.Animals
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
        public Animal Animal { get; set; }

        // Récupère l’animal à supprimer
        public IActionResult OnGet(int id)
        {
            Animal = _context.Animals
                             .FirstOrDefault(a => a.Id == id);

            if (Animal == null)
                return NotFound();

            return Page();
        }

        // Confirme et supprime l’animal
        public IActionResult OnPost()
        {
            var animalInDb = _context.Animals.FirstOrDefault(a => a.Id == Animal.Id);

            if (animalInDb == null)
                return NotFound();

            _context.Animals.Remove(animalInDb);
            _context.SaveChanges();

            return RedirectToPage("/Animals/Index");
        }
    }
}

