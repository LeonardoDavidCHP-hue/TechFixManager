using System.ComponentModel.DataAnnotations;

namespace TechFixManager.Models
{
    public class Equipo
    {
        [Key]
        public int IdEquipo { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public string Serie { get; set; } = string.Empty;

        public int IdCliente { get; set; }
        public Cliente? Cliente { get; set; }
        public ICollection<OrdenServicio> OrdenesServicio { get; set; } = new List<OrdenServicio>();
    }
}
