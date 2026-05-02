using Microsoft.AspNetCore.Mvc;
using Tiendita_biker.Models;
using Tiendita_biker.Repositories;

namespace Tiendita_biker.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ProductoRepository _repo;

        public ProductosController(ProductoRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var lista = _repo.Listar();
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Producto p)
        {
            if (!ModelState.IsValid)
                return View(p);

            _repo.Insertar(p);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var producto = _repo.Buscar(id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        [HttpPost]
        public IActionResult Edit(Producto p)
        {
            if (!ModelState.IsValid)
                return View(p);

            _repo.Actualizar(p);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _repo.Eliminar(id);
            return RedirectToAction("Index");
        }

        public IActionResult CambiarEstado(int id, string estado)
        {
            _repo.CambiarEstado(id, estado);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult ObtenerProducto(int id)
        {
            var producto = _repo.Buscar(id);
            return Json(producto);
        }
    }
}