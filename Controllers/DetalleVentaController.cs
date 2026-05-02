using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Tiendita_biker.Models;
using Tiendita_biker.Repositories;

namespace Tiendita_biker.Controllers
{
    public class DetalleVentaController : Controller
    {
        private readonly DetalleVentaRepository _repo;
        private readonly ProductoRepository _productoRepo;

        public DetalleVentaController(DetalleVentaRepository repo, ProductoRepository productoRepo)
        {
            _repo = repo;
            _productoRepo = productoRepo;
        }

        public IActionResult Index(int ventaId)
        {
            var lista = _repo.Listar(ventaId);

            ViewBag.VentaId = ventaId;
            CargarProductos();

            return View(lista);
        }

        [HttpPost]
        public IActionResult Agregar(DetalleVenta d)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", new { ventaId = d.VentaId });
            }

            _repo.Insertar(d);

            return RedirectToAction("Index", new { ventaId = d.VentaId });
        }

        public IActionResult Eliminar(int id, int ventaId)
        {
            _repo.Eliminar(id);

            return RedirectToAction("Index", new { ventaId });
        }

        public IActionResult Limpiar(int ventaId)
        {
            _repo.Limpiar(ventaId);

            return RedirectToAction("Index", new { ventaId });
        }

        private void CargarProductos()
        {
            var productos = _productoRepo.Listar();
            ViewBag.Productos = new SelectList(productos, "Id", "Articulo");
        }
    }
}