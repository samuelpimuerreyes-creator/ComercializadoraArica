using Microsoft.AspNetCore.Mvc;
using ComercializadoraArica.Models;

namespace ComercializadoraArica.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductoDAL _dal;

        public HomeController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection")!;
            _dal = new ProductoDAL(connectionString);
        }

        // Muestra la lista de productos y la verifica la sesión
        public IActionResult Index(string categoriaBusqueda = "Todas")
        {
            // 1. Validar que el usuario haya iniciado sesión
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioLogueado")))
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Pasar datos a la vista
            ViewBag.Usuario = HttpContext.Session.GetString("UsuarioLogueado");
            ViewBag.ConexionExitosa = _dal.ProbarConexion();
            ViewBag.CategoriaSeleccionada = categoriaBusqueda;

            List<Producto> productos = _dal.ObtenerProductos(categoriaBusqueda);
            return View(productos);
        }

        // Agregar un nuevo producto
        [HttpPost]
        public IActionResult Agregar(Producto producto)
        {
            // Validar sesión antes de realizar la acción
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioLogueado")))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!string.IsNullOrEmpty(producto.Nombre))
            {
                _dal.AgregarProducto(producto);
            }
            return RedirectToAction("Index");
        }

        // Eliminar un producto por ID
        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            // Validar sesión antes de realizar la acción
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioLogueado")))
            {
                return RedirectToAction("Login", "Account");
            }

            _dal.EliminarProducto(id);
            return RedirectToAction("Index");
        }
    }
}