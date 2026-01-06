using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Clinique_VeterinaireApp.Pages.Proprietaires
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class AddModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // Injecter DbContext et UserManager
        public AddModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public ProprietaireInput Proprietaire { get; set; }

        // Classe pour la validation
        public class ProprietaireInput
        {
            [Required(ErrorMessage = "Le nom est obligatoire")]
            public string Nom { get; set; }

            [Required(ErrorMessage = "Le prénom est obligatoire")]
            public string Prenom { get; set; }

            [EmailAddress(ErrorMessage = "Email invalide")]
            public string Email { get; set; }

            [Phone(ErrorMessage = "Téléphone invalide")]
            public string Telephone { get; set; }
        }

        public void OnGet()
        {
            // Rien à faire pour l'affichage initial
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Afficher les erreurs dans la console
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var e in errors)
                    Console.WriteLine(e.ErrorMessage);

                return Page();
            }

            // Récupérer l'ID de l'utilisateur connecté
            var userId = _userManager.GetUserId(User);

            // Créer un nouvel objet Proprietaire avec UserId
            var proprietaireToAdd = new Proprietaire
            {
                Nom = Proprietaire.Nom,
                Prenom = Proprietaire.Prenom,
                Email = Proprietaire.Email,
                Telephone = Proprietaire.Telephone,
                UserId = userId // ⚡ obligatoire pour éviter l'erreur SQL
            };

            _context.Proprietaires.Add(proprietaireToAdd);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}

