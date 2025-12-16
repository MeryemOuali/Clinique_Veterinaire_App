using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace Clinique_VeterinaireApp.Pages.Animals
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Animal Animal { get; set; }

        public SelectList ProprietairesSelectList { get; set; }

        public IActionResult OnGet(int id)
        {
            Animal = _context.Animals
                             .FirstOrDefault(a => a.Id == id);

            if (Animal == null)
                return NotFound();

            // Liste des propriétaires pour le dropdown
            ProprietairesSelectList = new SelectList(
                _context.Proprietaires
                        .Select(p => new { p.Id, NomComplet = p.Nom + " " + p.Prenom })
                        .ToList(),
                "Id",
                "NomComplet",
                Animal.ProprietaireId // sélectionne le propriétaire actuel
            );

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                // Recharger le dropdown si validation échoue
                ProprietairesSelectList = new SelectList(
                    _context.Proprietaires
                            .Select(p => new { p.Id, NomComplet = p.Nom + " " + p.Prenom })
                            .ToList(),
                    "Id",
                    "NomComplet",
                    Animal.ProprietaireId
                );
                return Page();
            }

            var animalInDb = _context.Animals.FirstOrDefault(a => a.Id == Animal.Id);

            if (animalInDb == null)
                return NotFound();

            // Mettre à jour les propriétés
            animalInDb.Nom = Animal.Nom;
            animalInDb.Espece = Animal.Espece;
            animalInDb.Race = Animal.Race;
            animalInDb.DateNaissance = Animal.DateNaissance;
            animalInDb.ProprietaireId = Animal.ProprietaireId;

            _context.SaveChanges();

            return RedirectToPage("/Animals/Index");
        }
    }
}


