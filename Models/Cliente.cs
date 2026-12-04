using System.ComponentModel.DataAnnotations;

namespace TechFixManager.Models
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;
    }
}