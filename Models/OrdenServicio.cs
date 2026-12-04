using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechFixManager.Models
{
    public class OrdenServicio
    {
        [Key]
        public int IdOrdenServicio { get; set; }

        [Required]
        public int IdEquipo { get; set; }

        [ForeignKey("IdEquipo")]
        public Equipo? Equipo { get; set; }

        [Required]
        public DateTime FechaRecepcion { get; set; }

        [Required]
        [StringLength(500)]
        public string ProblemaReportado { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = "Recibido";

        [StringLength(50)]
        public string Prioridad { get; set; } = "Normal";

        [StringLength(1000)]
        public string? Observaciones { get; set; }
    }
}