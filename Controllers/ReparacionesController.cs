using TechFixManager.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using TechFixManager.Data;
using TechFixManager.Models;

namespace TechFixManager.Controllers
{
    [AutorizarRol(Roles.Administrador, Roles.Tecnico)]
    public class ReparacionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReparacionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var reparaciones = _context.Reparaciones
                .Include(r => r.Equipo)
                .Include(r => r.OrdenServicio)
                .ToList();

            return View(reparaciones);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            CargarListas();
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Reparacion reparacion)
        {
            if (ModelState.IsValid)
            {
                _context.Reparaciones.Add(reparacion);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            CargarListas(reparacion);
            return View(reparacion);
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var reparacion = _context.Reparaciones
                .FirstOrDefault(r => r.IdReparacion == id);

            if (reparacion == null)
            {
                return NotFound();
            }

            CargarListas(reparacion);
            return View(reparacion);
        }

        [HttpPost]
        public IActionResult Editar(Reparacion reparacion)
        {
            if (ModelState.IsValid)
            {
                _context.Reparaciones.Update(reparacion);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            CargarListas(reparacion);
            return View(reparacion);
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var reparacion = _context.Reparaciones.Find(id);

            if (reparacion == null)
            {
                return NotFound();
            }

            _context.Reparaciones.Remove(reparacion);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Busca la última orden activa del equipo seleccionado
        [HttpGet]
        public IActionResult ObtenerUltimaOrden(int idEquipo)
        {
            var orden = _context.OrdenesServicio
                .Where(o => o.IdEquipo == idEquipo && o.Estado != "Entregado")
                .OrderByDescending(o => o.FechaRecepcion)
                .ThenByDescending(o => o.IdOrdenServicio)
                .FirstOrDefault();

            if (orden == null)
            {
                return Json(null);
            }

            return Json(new
            {
                idOrdenServicio = orden.IdOrdenServicio,
                fechaRecepcion = orden.FechaRecepcion.ToString("dd/MM/yyyy"),
                problemaReportado = orden.ProblemaReportado,
                estado = orden.Estado,
                prioridad = orden.Prioridad,
                observaciones = orden.Observaciones
            });
        }

        private void CargarListas(Reparacion? reparacion = null)
        {
            ViewBag.Equipos = _context.Equipos
                .Select(e => new SelectListItem
                {
                    Value = e.IdEquipo.ToString(),
                    Text = e.Marca + " " + e.Modelo +
                           " (Serie: " + e.Serie + ")",
                    Selected = reparacion != null &&
                               e.IdEquipo == reparacion.IdEquipo
                })
                .ToList();

            ViewBag.OrdenesServicio = _context.OrdenesServicio
                .Include(o => o.Equipo)
                .Select(o => new SelectListItem
                {
                    Value = o.IdOrdenServicio.ToString(),
                    Text = "Orden #" + o.IdOrdenServicio +
                           " - " +
                           (o.Equipo != null
                               ? o.Equipo.Marca + " " + o.Equipo.Modelo
                               : "Sin equipo") +
                           " - " + o.Estado,
                    Selected = reparacion != null &&
                               o.IdOrdenServicio == reparacion.IdOrdenServicio
                })
                .ToList();
        }
    }
}