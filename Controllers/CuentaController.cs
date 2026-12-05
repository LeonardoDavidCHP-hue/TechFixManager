using Microsoft.AspNetCore.Mvc;
using TechFixManager.Services;

namespace TechFixManager.Controllers
{
    public class CuentaController : Controller
    {
        private readonly UsuarioService usuarioSvc;

        public CuentaController(UsuarioService usuarioSvc)
        {
            this.usuarioSvc = usuarioSvc;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (HttpContext.Session.GetInt32("usuarioId") != null)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string? correo, string? password, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Ingresa tu correo y tu contraseña.";
                ViewBag.Correo = correo;
                return View();
            }

            var usuario = usuarioSvc.Login(correo, password);

            if (usuario == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                ViewBag.Correo = correo;
                return View();
            }

            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("usuarioId", usuario.IdUsuario);
            HttpContext.Session.SetString("usuario", usuario.Nombre);
            HttpContext.Session.SetString("rol", usuario.Rol);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult AccesoDenegado()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }
    }
}
