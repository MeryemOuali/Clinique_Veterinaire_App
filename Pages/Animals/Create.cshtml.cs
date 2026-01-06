using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Clinique_VeterinaireApp.Pages.Animals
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
        public Animal Animal { get; set; }

        public SelectList ProprietairesSelectList { get; set; }

        public void OnGet()
        {
            ProprietairesSelectList = new SelectList(_context.Proprietaires, "Id", "Nom");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    Console.WriteLine($"❌ {error.Key}");
                    foreach (var e in error.Value.Errors)
                    {
                        Console.WriteLine($"   → {e.ErrorMessage}");
                    }
                }

                ProprietairesSelectList =
                    new SelectList(_context.Proprietaires, "Id", "Nom");

                return Page();
            }

            Console.WriteLine("✅ INSERT EN COURS...");
            _context.Animals.Add(Animal);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Animals/Index");
        }

    }
}

