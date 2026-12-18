using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaSeguridadDemo.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public RegisterModel(
            UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "El correo es obligatorio")]
            [EmailAddress(ErrorMessage = "Correo no válido")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "La contraseña es obligatoria")]
            [StringLength(100, MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = "";

            [Required(ErrorMessage = "Confirma la contraseña")]
            [DataType(DataType.Password)]
            [Compare("Password",
                ErrorMessage = "Las contraseñas no coinciden")]
            public string ConfirmPassword { get; set; } = "";
        }

        // MOSTRAR FORMULARIO

        public void OnGet()
        {
        }

        // REGISTRAR USUARIO

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var usuario = new IdentityUser
            {
                UserName = Input.Email.Trim(),
                Email = Input.Email.Trim()
            };

            var resultado = await _userManager.CreateAsync(
                usuario,
                Input.Password);

            if (resultado.Succeeded)
            {
                return RedirectToPage(
                    "./RegisterConfirmation",
                    new
                    {
                        email = usuario.Email,
                        returnUrl = Url.Content("~/")
                    });
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return Page();
        }
    }
}