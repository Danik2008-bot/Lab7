using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebLabsV06.DAL.Entities;

namespace WebLabsV06.Areas.Identity.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signIn;
        public LogoutModel(SignInManager<ApplicationUser> signIn) => _signIn = signIn;
        public void OnGet() { }
        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            await _signIn.SignOutAsync();
            return LocalRedirect(returnUrl ?? "/");
        }
    }
}
