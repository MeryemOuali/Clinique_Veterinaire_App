using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Clinique_VeterinaireApp.Pages.Receptionniste.Clients
{
    [Authorize(Roles = "Receptionniste")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Proprietaire Client { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Client = await _context.Proprietaires
                .Include(p => p.Animaux)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Client == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Client).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientExists(Client.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("/Receptionniste/Clients/Index");
        }

        private bool ClientExists(int id)
        {
            return _context.Proprietaires.Any(e => e.Id == id);
        }
    }
}

