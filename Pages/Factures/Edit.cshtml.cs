using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Clinique_VeterinaireApp.Pages.Factures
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
        public FactureInput Facture { get; set; }

        public SelectList ClientsSelectList { get; set; }

        public class FactureInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Le client est obligatoire")]
            public string ClientId { get; set; }

            [Required(ErrorMessage = "Le montant est obligatoire")]
            [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à 0")]
            public decimal Montant { get; set; }

            public string Description { get; set; }

            [Required(ErrorMessage = "Le mode de paiement est obligatoire")]
            public string ModePaiement { get; set; }

            public bool EstPaye { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var factureFromDb = await _context.Factures.FindAsync(id);
            if (factureFromDb == null)
                return NotFound();

            Facture = new FactureInput
            {
                Id = factureFromDb.Id,
                ClientId = factureFromDb.ClientId,
                Montant = factureFromDb.Montant,
                Description = factureFromDb.Description,
                ModePaiement = factureFromDb.ModePaiement,
                EstPaye = factureFromDb.EstPaye
            };

            ClientsSelectList = new SelectList(_context.Users, "Id", "UserName");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ClientsSelectList = new SelectList(_context.Users, "Id", "UserName");
                return Page();
            }

            var factureFromDb = await _context.Factures.FindAsync(Facture.Id);
            if (factureFromDb == null)
                return NotFound();

            // Mise à jour
            factureFromDb.ClientId = Facture.ClientId;
            factureFromDb.Montant = Facture.Montant;
            factureFromDb.Description = Facture.Description;
            factureFromDb.ModePaiement = Facture.ModePaiement;
            factureFromDb.EstPaye = Facture.EstPaye;

            _context.Entry(factureFromDb).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("/Factures/Index");
        }
    }
}

