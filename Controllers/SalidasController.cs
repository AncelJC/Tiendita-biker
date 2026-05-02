
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tiendita_biker.Models;
using Tiendita_biker.Data;

public class SalidasController : Controller
{
    private readonly ApplicationDbContext _context;

    public SalidasController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()    
    {
        return View(await _context.Salidas.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salida = await _context.Salidas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (salida == null)
        {
            return NotFound();
        }

        return View(salida);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,ReleaseDate,Genre,Price")] Salida salida)
    {
        if (ModelState.IsValid)
        {
            _context.Add(salida);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(salida);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salida = await _context.Salidas.FindAsync(id);
        if (salida == null)
        {
            return NotFound();
        }
        return View(salida);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,ReleaseDate,Genre,Price")] Salida salida)
    {
        if (id != salida.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(salida);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalidaExists(salida.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(salida);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salida = await _context.Salidas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (salida == null)
        {
            return NotFound();
        }

        return View(salida);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var salida = await _context.Salidas.FindAsync(id);
        if (salida != null)
        {
            _context.Salidas.Remove(salida);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SalidaExists(int? id)
    {
        return _context.Salidas.Any(e => e.Id == id);
    }
}
