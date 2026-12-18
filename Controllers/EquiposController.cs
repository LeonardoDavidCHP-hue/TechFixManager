using TechFixManager.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using TechFixManager.Data;
using TechFixManager.Models;

namespace TechFixManager.Controllers
{
    [AutorizarRol(Roles.Administrador)]
    public class EquiposController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquiposController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var equipos = _context.Equipos.Include(e => e.Cliente).ToList();
            return View(equipos);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            ViewBag.Clientes = _context.Clientes
                .Select(c => new SelectListItem
                {
                    Value = c.IdCliente.ToString(),
                    Text = c.Nombres + " " + c.Apellidos
                })
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Crear(Equipo equipo)
        {
            if (ModelState.IsValid)
            {
                _context.Equipos.Add(equipo);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Clientes = _context.Clientes
                .Select(c => new SelectListItem
                {
                    Value = c.IdCliente.ToString(),
                    Text = c.Nombres + " " + c.Apellidos
                })
                .ToList();

            return View(equipo);
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var equipo = _context.Equipos.Find(id);

            if (equipo == null)
            {
                return NotFound();
            }

            ViewBag.Clientes = _context.Clientes
                .Select(c => new SelectListItem
                {
                    Value = c.IdCliente.ToString(),
                    Text = c.Nombres + " " + c.Apellidos
                })
                .ToList();

            return View(equipo);
        }

        [HttpPost]
        public IActionResult Editar(Equipo equipo)
        {
            if (ModelState.IsValid)
            {
                _context.Equipos.Update(equipo);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Clientes = _context.Clientes
                .Select(c => new SelectListItem
                {
                    Value = c.IdCliente.ToString(),
                    Text = c.Nombres + " " + c.Apellidos
                })
                .ToList();

            return View(equipo);
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var equipo = _context.Equipos.Find(id);

            if (equipo == null)
            {
                return NotFound();
            }

            _context.Equipos.Remove(equipo);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}