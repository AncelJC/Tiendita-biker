using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Tiendita_biker.Models;
using Tiendita_biker.Repositories;

namespace Tiendita_biker.Controllers
{
    public class EntradasController : Controller
    {
        private readonly EntradaRepository _repo;
        private readonly ProductoRepository _productoRepo;

        public EntradasController(EntradaRepository repo, ProductoRepository productoRepo)
        {
            _repo = repo;
            _productoRepo = productoRepo;
        }

        public IActionResult Index()
        {
            var lista = _repo.Listar();
            return View(lista);
        }

        public IActionResult Create()
        {
            CargarProductos();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Entrada e)
        {
            if (!ModelState.IsValid)
            {
                CargarProductos();
                return View(e);
            }

            _repo.Insertar(e);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var entrada = _repo.Buscar(id);
            if (entrada == null) return NotFound();

            CargarProductos();
            return View(entrada);
        }

        [HttpPost]
        public IActionResult Edit(Entrada e)
        {
            if (!ModelState.IsValid)
            {
                CargarProductos();
                return View(e);
            }

            _repo.Actualizar(e);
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

        private void CargarProductos()
        {
            var productos = _productoRepo.Listar();
            ViewBag.Productos = new SelectList(productos, "Id", "Articulo");
        }
    }
}