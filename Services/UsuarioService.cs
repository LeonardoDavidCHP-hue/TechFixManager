using TechFixManager.Data;
using TechFixManager.Models;

namespace TechFixManager.Services
{
    public class UsuarioService
    {
        private readonly ApplicationDbContext _context;

        public UsuarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Usuario? Login(string correo, string password)
        {
            string correoLimpio = correo.Trim();
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Correo == correoLimpio);
            if (usuario == null) return null;

            try
            {
                if (!BCrypt.Net.BCrypt.Verify(password, usuario.Password))
                    return null;
            }
            catch (Exception)
            {
                return null;
            }

            return usuario;
        }
    }
}
