using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace Clinique_VeterinaireApp.Pages.Admin.Settings
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ? OBLIGATOIRE pour le formulaire Razor
        [BindProperty]
        public Setting Setting { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Settings.Add(Setting);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}

