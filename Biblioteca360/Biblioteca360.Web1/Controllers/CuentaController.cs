using Biblioteca360.Web1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca360.Web1.Controllers
{
    public class CuentaController : Controller
    {
        private readonly SignInManager<IdentityUser> sesion;

        public CuentaController(
            SignInManager<IdentityUser> sesion)
        {
            this.sesion = sesion;
        }

        // MOSTRAR FORMULARIO DE LOGIN

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Entrar(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            return View(new EntradaCuenta());
        }

        // PROCESAR INICIO DE SESIÓN

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Entrar(
            EntradaCuenta datos,
            string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(datos);
            }

            var resultado = await sesion.PasswordSignInAsync(
                datos.Correo.Trim(),
                datos.Clave,
                isPersistent: false,
                lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                // Volver a la página solicitada
                // solamente si pertenece a nuestra web
                if (Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl!);
                }

                return RedirectToAction(
                    "Index", "Practica");
            }

            ModelState.AddModelError(
                "",
                "No se pudo iniciar sesión. Comprueba tus datos " +
                "o inténtalo más tarde.");

            return View(datos);
        }

        // CERRAR SESIÓN

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Salir()
        {
            await sesion.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        // ACCESO DENEGADO

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Denegado()
        {
            Response.StatusCode =
                StatusCodes.Status403Forbidden;

            return View();
        }
    }
}
