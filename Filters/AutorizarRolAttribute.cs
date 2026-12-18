using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TechFixManager.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AutorizarRolAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] roles;

        public AutorizarRolAttribute(params string[] roles)
        {
            this.roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var request = context.HttpContext.Request;
            var session = context.HttpContext.Session;

            if (session.GetInt32("usuarioId") == null)
            {
                string? returnUrl = request.Method == HttpMethods.Get
                    ? request.Path + request.QueryString
                    : null;

                context.Result = new RedirectToActionResult("Login", "Cuenta", new { returnUrl });
                return;
            }

            string? rol = session.GetString("rol");
            if (roles.Length > 0 && (rol == null || !roles.Contains(rol)))
            {
                context.Result = new RedirectToActionResult("AccesoDenegado", "Cuenta", null);
                return;
            }

            context.HttpContext.Response.Headers["Cache-Control"] = "no-store";
        }
    }
}
