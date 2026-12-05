using System.ComponentModel.DataAnnotations;

namespace TechFixManager.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(100), EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Rol { get; set; } = Roles.Tecnico;

    }
}
