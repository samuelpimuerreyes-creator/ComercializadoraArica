using Microsoft.AspNetCore.Mvc;
using ComercializadoraArica.Models;

namespace ComercializadoraArica.Controllers
{
    public class AccountController : Controller
    {
        private readonly UsuarioDAL _usuarioDal;

        public AccountController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection")!;
            _usuarioDal = new UsuarioDAL(connectionString);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string usuario, string clave)
        {
            if (_usuarioDal.ValidarUsuario(usuario, clave))
            {
                // Guardar usuario en la sesión
                HttpContext.Session.SetString("UsuarioLogueado", usuario);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View();
        }

        public IActionResult Logout()
        {
            // Cerrar sesión
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}