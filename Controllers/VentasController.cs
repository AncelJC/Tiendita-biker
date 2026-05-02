using Microsoft.AspNetCore.Mvc;
using Tiendita_biker.Models;
using Tiendita_biker.Repositories;

namespace Tiendita_biker.Controllers
{
    public class VentasController : Controller
    {
        private readonly VentaRepository _repo;

        public VentasController(VentaRepository repo)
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
        public IActionResult Create(Venta v)
        {
            if (string.IsNullOrEmpty(v.Cliente))
                v.Cliente = "SIN CLIENTE";

            var result = _repo.Insertar(v.Cliente);

            return RedirectToAction("Index", "DetalleVenta", new { ventaId = result.VentaId });
        }

        public IActionResult Edit(int id)
        {
            var venta = _repo.Buscar(id);
            if (venta == null) return NotFound();

            return View(venta);
        }

        [HttpPost]
        public IActionResult Edit(Venta v)
        {
            if (!ModelState.IsValid)
                return View(v);

            _repo.Actualizar(v);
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

        public IActionResult DetailsVenta(int id)
        {
            ViewBag.VentaId = id;
            return View();
        }
    }
}