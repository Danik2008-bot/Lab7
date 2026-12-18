using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebLabsV06.DAL.Entities;

namespace WebLabsV06.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly SignInManager<ApplicationUser> _signIn;
        public RegisterModel(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
        {
            _users = users;
            _signIn = signIn;
        }
        [BindProperty, Required, EmailAddress] public string Email { get; set; }
        [BindProperty, Required] public string Password { get; set; }
        public void OnGet() { }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            var user = new ApplicationUser { UserName = Email, Email = Email };
            var result = await _users.CreateAsync(user, Password);
            if (result.Succeeded)
            {
                await _signIn.SignInAsync(user, false);
                return LocalRedirect("/");
            }
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return Page();
        }
    }
}
