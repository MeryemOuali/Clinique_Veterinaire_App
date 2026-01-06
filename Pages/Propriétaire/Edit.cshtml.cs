using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Clinique_VeterinaireApp.Pages.Proprietaires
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
        public ProprietaireInput Proprietaire { get; set; }

        // Classe pour la validation côté serveur
        public class ProprietaireInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Le nom est obligatoire")]
            public string Nom { get; set; }

            [Required(ErrorMessage = "Le prénom est obligatoire")]
            public string Prenom { get; set; }

            [EmailAddress(ErrorMessage = "Email invalide")]
            public string Email { get; set; }

            [Phone(ErrorMessage = "Téléphone invalide")]
            public string Telephone { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var proprietaire = await _context.Proprietaires.FindAsync(id);
            if (proprietaire == null)
                return NotFound();

            // Remplir le formulaire
            Proprietaire = new ProprietaireInput
            {
                Id = proprietaire.Id,
                Nom = proprietaire.Nom,
                Prenom = proprietaire.Prenom,
                Email = proprietaire.Email,
                Telephone = proprietaire.Telephone
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Afficher les erreurs dans la console pour débogage
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var e in errors)
                    Console.WriteLine(e.ErrorMessage);

                return Page();
            }

            var proprietaireFromDb = await _context.Proprietaires.FindAsync(Proprietaire.Id);
            if (proprietaireFromDb == null)
                return NotFound();

            // Mettre à jour uniquement les champs modifiables
            proprietaireFromDb.Nom = Proprietaire.Nom;
            proprietaireFromDb.Prenom = Proprietaire.Prenom;
            proprietaireFromDb.Email = Proprietaire.Email;
            proprietaireFromDb.Telephone = Proprietaire.Telephone;

            // Marquer l'entité comme modifiée
            _context.Entry(proprietaireFromDb).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
