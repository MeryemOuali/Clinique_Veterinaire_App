using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinique_VeterinaireApp.Pages.Inventaire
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
        public InventaireItem Item { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Item = await _context.Inventaire.FindAsync(id);

            if (Item == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // ✅ Charger l'entité EXISTANTE
            var itemFromDb = await _context.Inventaire.FindAsync(Item.Id);

            if (itemFromDb == null)
                return NotFound();

            // ✅ Mise à jour DES CHAMPS UNIQUEMENT
            itemFromDb.Nom = Item.Nom;
            itemFromDb.Type = Item.Type;
            itemFromDb.Quantite = Item.Quantite;
            itemFromDb.Description = Item.Description;

            // ❌ PAS DE Attach
            // ❌ PAS DE EntityState.Modified

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}