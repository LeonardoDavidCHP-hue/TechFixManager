using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechFixManager.Data;
using TechFixManager.Filters;
using TechFixManager.Models;

namespace TechFixManager.Controllers
{
    [AutorizarRol(Roles.Administrador, Roles.Tecnico)]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, string? estado)
        {
            var consulta = _context.Reparaciones
                .AsNoTracking()
                .Include(r => r.Equipo)
                    .ThenInclude(e => e!.Cliente)
                .AsQueryable();

            if (desde.HasValue)
                consulta = consulta.Where(r => r.FechaIngreso >= desde.Value.Date);

            if (hasta.HasValue)
                consulta = consulta.Where(r => r.FechaIngreso < hasta.Value.Date.AddDays(1));

            if (!string.IsNullOrWhiteSpace(estado))
                consulta = consulta.Where(r => r.Estado == estado);

            var historial = await consulta
                .OrderByDescending(r => r.FechaIngreso)
                .ThenByDescending(r => r.IdReparacion)
                .ToListAsync();

            var ordenes = await _context.OrdenesServicio.AsNoTracking().ToListAsync();

            var estados = await _context.Reparaciones
                .AsNoTracking()
                .Select(r => r.Estado)
                .Distinct()
                .OrderBy(e => e)
                .ToListAsync();

            var estadosCerrados = new[] { "Entregado", "Finalizado" };

            bool EsEntregada(Reparacion r) =>
                estadosCerrados.Contains(r.Estado, StringComparer.OrdinalIgnoreCase);

            var modelo = new ReporteViewModel
            {
                Desde = desde,
                Hasta = hasta,
                Estado = estado,
                EstadosDisponibles = estados,
                Historial = historial,
                TotalReparaciones = historial.Count,
                TotalOrdenes = ordenes.Count,
                IngresosAcumulados = historial.Where(EsEntregada).Sum(r => r.Costo),
                PendienteDeCobro = historial.Where(r => !EsEntregada(r)).Sum(r => r.Costo),
                ReparacionesPorEstado = historial
                    .GroupBy(r => r.Estado)
                    .Select(g => new ReporteEstadoItem
                    {
                        Estado = string.IsNullOrWhiteSpace(g.Key) ? "Sin estado" : g.Key,
                        Cantidad = g.Count(),
                        Total = g.Sum(r => r.Costo)
                    })
                    .OrderByDescending(x => x.Cantidad)
                    .ToList(), OrdenesPorEstado = ordenes
                    .GroupBy(o => o.Estado)
                    .Select(g => new ReporteEstadoItem
                    {
                        Estado = g.Key,
                        Cantidad = g.Count()
                    })
                    .OrderByDescending(x => x.Cantidad)
                    .ToList()
            };

            return View(modelo);
        }
    }
}
