using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebLabsV06.DAL.Entities;

namespace WebLabsV06.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signIn;
        public LoginModel(SignInManager<ApplicationUser> signIn) => _signIn = signIn;
        [BindProperty, Required, EmailAddress] public string Email { get; set; }
        [BindProperty, Required] public string Password { get; set; }
        public void OnGet() { }
        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            if (!ModelState.IsValid) return Page();
            var result = await _signIn.PasswordSignInAsync(Email, Password, false, false);
            if (result.Succeeded) return LocalRedirect(returnUrl ?? "/");
            ModelState.AddModelError("", "Неверный email или пароль");
            return Page();
        }
    }
}
