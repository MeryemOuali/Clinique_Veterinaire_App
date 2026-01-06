using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using Clinique_VeterinaireApp.Data.Models;

namespace Clinique_VeterinaireApp.Pages.Client.Profile
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public ApplicationUser Client { get; set; }

        public async Task OnGetAsync()
        {
            Client = await _userManager.GetUserAsync(User);
        }
    }
}

