using Clinique_VeterinaireApp.Data.Models; // IMPORTANT
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace Clinique_VeterinaireApp.Pages.Admin.Users
{
    [Authorize(Roles = "Administrateur")]
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // ? PROPRIÉTÉ OBLIGATOIRE
        public IList<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();

        public void OnGet()
        {
            Users = _userManager.Users.ToList();
        }
    }
}
