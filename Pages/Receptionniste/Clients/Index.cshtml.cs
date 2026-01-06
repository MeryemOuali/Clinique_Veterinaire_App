using Clinique_VeterinaireApp.Data;
using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace Clinique_VeterinaireApp.Pages.Receptionniste.Clients
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Proprietaire> Proprietaires { get; set; }

        public void OnGet()
        {
            Proprietaires = _context.Proprietaires.ToList();
        }
    }
}
