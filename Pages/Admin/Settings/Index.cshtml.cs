using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Clinique_VeterinaireApp.Pages.Admin.Settings
{
    public class IndexModel : PageModel
    {
        // ? Injection du DbContext
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ? Données à afficher
        public IList<Setting> SettingsList { get; set; }

        // ? Accès aux données
        public async Task OnGetAsync()
        {
            SettingsList = await _context.Settings.ToListAsync();
        }
    }
}

