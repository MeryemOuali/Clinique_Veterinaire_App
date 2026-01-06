using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Clinique_VeterinaireApp.Pages.Receptionniste.Animaux
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Animal Animal { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Animal = await _context.Animals
                .Include(a => a.Proprietaire)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (Animal == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Animal).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Animals.Any(a => a.Id == Animal.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("/Receptionniste/Animaux/Index");
        }
    }
}
