using TechFixManager.Models;

namespace TechFixManager.Data
{
    public static class DbInicializador
    {
        public static void Inicializar(ApplicationDbContext context)
        {
            var sinHash = context.Usuarios.Where(u => !u.Password.StartsWith("$2")).ToList();
            foreach (var u in sinHash)
                u.Password = BCrypt.Net.BCrypt.HashPassword(u.Password);

            if (!context.Usuarios.Any(u => u.Correo == "admin@techfix.com"))
            {
                context.Usuarios.Add(new Usuario
                {
                    Nombre = "Administrador",
                    Correo = "admin@techfix.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Admin123*"),
                    Rol = Roles.Administrador
                });
            }

            if (!context.Usuarios.Any(u => u.Correo == "tecnico@techfix.com"))
            {
                context.Usuarios.Add(new Usuario
                {
                    Nombre = "Técnico de prueba",
                    Correo = "tecnico@techfix.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Tecnico123*"),
                    Rol = Roles.Tecnico
                });
            }

            context.SaveChanges();
        }
    }
}
