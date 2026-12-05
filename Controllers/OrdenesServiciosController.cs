
using TechFixManager.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechFixManager.Data;
using TechFixManager.Models;

[AutorizarRol(Roles.Administrador, Roles.Tecnico)]
public class OrdenesServiciosController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdenesServiciosController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var ordenes = await _context.OrdenesServicio
            .Include(o => o.Equipo)
            .ToListAsync();

        return View(ordenes);
    }

    public async Task<IActionResult> Details(int? idordenservicio)
    {
        if (idordenservicio == null)
        {
            return NotFound();
        }

        var ordenservicio = await _context.OrdenesServicio
            .FirstOrDefaultAsync(m => m.IdOrdenServicio == idordenservicio);
        if (ordenservicio == null)
        {
            return NotFound();
        }

        return View(ordenservicio);
    }

    public IActionResult Create()
    {
        ViewData["IdEquipo"] = new SelectList(_context.Equipos, "IdEquipo", "Modelo");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdOrdenServicio,IdEquipo,Equipo,FechaRecepcion,ProblemaReportado,Estado,Prioridad,Observaciones")] OrdenServicio ordenservicio)
    {
        if (ModelState.IsValid)
        {
            _context.Add(ordenservicio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["IdEquipo"] = new SelectList(
    _context.Equipos,
    "IdEquipo",
    "Modelo",
    ordenservicio.IdEquipo
);

        
        return View(ordenservicio);
    }

    public async Task<IActionResult> Edit(int? idordenservicio)
    {
        if (idordenservicio == null)
        {
            return NotFound();
        }

        var ordenservicio = await _context.OrdenesServicio.FindAsync(idordenservicio);
        if (ordenservicio == null)
        {
            return NotFound();
        }
        return View(ordenservicio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idordenservicio, [Bind("IdOrdenServicio,IdEquipo,Equipo,FechaRecepcion,ProblemaReportado,Estado,Prioridad,Observaciones")] OrdenServicio ordenservicio)
    {
        if (idordenservicio != ordenservicio.IdOrdenServicio)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ordenservicio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrdenServicioExists(ordenservicio.IdOrdenServicio))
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
        return View(ordenservicio);
    }

    public async Task<IActionResult> Delete(int? idordenservicio)
    {
        if (idordenservicio == null)
        {
            return NotFound();
        }

        var ordenservicio = await _context.OrdenesServicio
            .FirstOrDefaultAsync(m => m.IdOrdenServicio == idordenservicio);
        if (ordenservicio == null)
        {
            return NotFound();
        }

        return View(ordenservicio);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idordenservicio)
    {
        var ordenservicio = await _context.OrdenesServicio.FindAsync(idordenservicio);
        if (ordenservicio != null)
        {
            _context.OrdenesServicio.Remove(ordenservicio);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OrdenServicioExists(int? idordenservicio)
    {
        return _context.OrdenesServicio.Any(e => e.IdOrdenServicio == idordenservicio);
    }
}
