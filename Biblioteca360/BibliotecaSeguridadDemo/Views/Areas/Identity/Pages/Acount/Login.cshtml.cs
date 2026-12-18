using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaSeguridadDemo.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser>
            _signInManager;

        public LoginModel(
            SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string ReturnUrl { get; set; } = "/";

        public class InputModel
        {
            [Required(ErrorMessage = "El correo es obligatorio")]
            [EmailAddress]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Escribe la contraseña")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = "";

            [Display(Name = "Recordarme")]
            public bool RememberMe { get; set; }
        }

        // MOSTRAR FORMULARIO

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = Url.IsLocalUrl(returnUrl)
                ? returnUrl!
                : Url.Content("~/");
        }

        // INICIAR SESIÓN

        public async Task<IActionResult> OnPostAsync(
            string? returnUrl = null)
        {
            ReturnUrl = Url.IsLocalUrl(returnUrl)
                ? returnUrl!
                : Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var resultado =
                await _signInManager.PasswordSignInAsync(
                    Input.Email.Trim(),
                    Input.Password,
                    Input.RememberMe,
                    lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                return LocalRedirect(ReturnUrl);
            }

            if (resultado.RequiresTwoFactor)
            {
                return RedirectToPage(
                    "./LoginWith2fa",
                    new
                    {
                        ReturnUrl,
                        RememberMe = Input.RememberMe
                    });
            }

            if (resultado.IsLockedOut)
            {
                return RedirectToPage("./Lockout");
            }

            ModelState.AddModelError(
                string.Empty,
                "No se pudo iniciar sesión. Revisa tus credenciales y la confirmación de la cuenta.");

            return Page();
        }
    }
}
