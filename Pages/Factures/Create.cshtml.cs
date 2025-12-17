using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Clinique_VeterinaireApp.Pages.Factures
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Facture Facture { get; set; }

        public SelectList ClientsSelectList { get; set; }

        public void OnGet()
        {
            ClientsSelectList = new SelectList(_context.Users, "Id", "UserName");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Facture.Date = DateTime.Now;

            _context.Factures.Add(Facture);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Factures/Index");
        }
    }
}

