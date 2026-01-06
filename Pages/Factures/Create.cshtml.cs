using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Clinique_VeterinaireApp.Pages.Factures
{
    [Authorize(Roles = "Administrateur,Assistant")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FactureInput Facture { get; set; }

        public SelectList ClientsSelectList { get; set; }

        // Classe pour la validation côté serveur
        public class FactureInput
        {
            [Required(ErrorMessage = "Le client est obligatoire")]
            public string ClientId { get; set; }

            [Required(ErrorMessage = "Le montant est obligatoire")]
            [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à 0")]
            public decimal Montant { get; set; }

            public string Description { get; set; } // optionnel

            [Required(ErrorMessage = "Le mode de paiement est obligatoire")]
            public string ModePaiement { get; set; } // ⚡ obligatoire

            public bool EstPaye { get; set; } = false; // false par défaut
        }

        public void OnGet()
        {
            ClientsSelectList = new SelectList(_context.Users, "Id", "UserName");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ClientsSelectList = new SelectList(_context.Users, "Id", "UserName");
                return Page();
            }

            var factureToAdd = new Facture
            {
                ClientId = Facture.ClientId,
                Montant = Facture.Montant,
                Description = Facture.Description,
                ModePaiement = Facture.ModePaiement,
                EstPaye = Facture.EstPaye,
                Date = DateTime.Now
            };

            _context.Factures.Add(factureToAdd);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Factures/Index");
        }
    }
}


