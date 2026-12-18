namespace TechFixManager.Models
{
    public class ReporteEstadoItem
    {
        public string Estado {get; set;} = string.Empty;
        public int Cantidad {get; set;}
        public decimal Total {get; set;}
    }

    public class ReporteViewModel
    {
        public DateTime? Desde {get; set;}
        public DateTime? Hasta {get; set;}
        public string? Estado {get; set;}
        public List<string> EstadosDisponibles {get; set;} = new();

        public int TotalReparaciones {get; set;}
        public int TotalOrdenes {get; set;}
        public decimal IngresosAcumulados {get; set;}
        public decimal PendienteDeCobro {get; set;}

        public List<ReporteEstadoItem> ReparacionesPorEstado {get; set;} = new();
        public List<ReporteEstadoItem> OrdenesPorEstado {get; set;} = new();
        public List<Reparacion> Historial {get; set;} = new();
    }
}
