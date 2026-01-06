using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using System.Threading.Tasks;

namespace Clinique_VeterinaireApp.Pages.Receptionniste.Clients
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Proprietaire Proprietaire { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Proprietaires.Add(Proprietaire);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Receptionniste/Clients/Index");
        }
    }
}

