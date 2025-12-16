using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Clinique_VeterinaireApp.Pages.Animals
{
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
                ProprietairesSelectList = new SelectList(_context.Proprietaires, "Id", "Nom");
                return Page();
            }

            _context.Animals.Add(Animal);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Animals/Index");
        }
    }
}

