using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechFixManager.Models
{
    public class Reparacion
    {
        [Key]
        public int IdReparacion { get; set; }

        public int? IdOrdenServicio { get; set; }

        [ForeignKey("IdOrdenServicio")]
        public OrdenServicio? OrdenServicio { get; set; }

        public int IdEquipo { get; set; }

        public string Problema { get; set; } = string.Empty;

        public string Diagnostico { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public decimal Costo { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime? FechaEntrega { get; set; }

        public Equipo? Equipo { get; set; }
    }
}