using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReportesMVC.Data;
using ReportesMVC.Models;
using System.Security.Claims;

namespace ReportesMVC.Controllers
{
    public class IngresoController : Controller
    {
        private readonly ReportesDbContext _db;

        public IngresoController(ReportesDbContext db)
        {
            _db = db;
        }

        // Muestra la vista de login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Procesa el login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Debe ingresar usuario y contraseña";
                return View();
            }

            // Buscar usuario activo
            var usuario = _db.Usuarios
                .FirstOrDefault(u => u.Username == username && u.Activo);

            if (usuario == null)
            {
                ViewBag.Error = "Credenciales inválidas";
                return View();
            }

            // Verificar contraseña
            var hasher = new PasswordHasher<Usuario>();
            var resultado = hasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Credenciales inválidas";
                return View();
            }

            // Crear sesión básica
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Username)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            ).Wait(); // versión simple sin async

            return RedirectToAction("Index", "Persona");
        }

        // Cerrar sesión
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            ).Wait();

            return RedirectToAction("Login");
        }
    }
}
