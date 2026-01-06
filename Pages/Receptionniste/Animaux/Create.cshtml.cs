using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Clinique_VeterinaireApp.Pages.Receptionniste.Animaux
{
    [Authorize(Roles = "Receptionniste")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Animal Animal { get; set; }

        // ? Liste des propriétaires pour le dropdown
        public List<Proprietaire> Proprietaires { get; set; }

        // ? Charger les propriétaires lors du GET
        public void OnGet()
        {
            Proprietaires = _context.Proprietaires.ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Recharger la liste en cas d'erreur de validation
                Proprietaires = _context.Proprietaires.ToList();
                return Page();
            }

            _context.Animals.Add(Animal);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Receptionniste/Animaux/Index");
        }
    }
}

