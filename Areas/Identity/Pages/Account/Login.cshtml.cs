using Clinique_VeterinaireApp.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public LoginModel(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; }

    public class InputModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await _signInManager.PasswordSignInAsync(
            Input.Email,
            Input.Password,
            Input.RememberMe,
            false);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Connexion échouée");
            return Page();
        }

        // 🔹 Récupérer l'utilisateur et ses rôles
        var user = await _userManager.FindByEmailAsync(Input.Email);
        var roles = await _userManager.GetRolesAsync(user);

        // 🔹 Redirection selon rôle
        if (roles.Contains("Administrateur"))
            return RedirectToPage("/Admin/Dashboard/Index");

        if (roles.Contains("Assistant"))
            return RedirectToPage("/Assistant/Dashboard/Index");

        if (roles.Contains("Receptionniste"))
            return RedirectToPage("/RendezVous/Index");

        return RedirectToPage("/Index"); // Client
    }
}

