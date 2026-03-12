using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using NetCoreSeguridadEmpleados.Repositories;

namespace NetCoreSeguridadEmpleados.Policies
{
    public class DeleteEmpleadoRequirement
        : AuthorizationHandler<DeleteEmpleadoRequirement>,
            IAuthorizationRequirement
    {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            DeleteEmpleadoRequirement requirement
        )
        {
            if (!context.User.Identity.IsAuthenticated)
                return;

            var filterContext = context.Resource as AuthorizationFilterContext;
            if (filterContext == null)
                return;

            var repo = filterContext.HttpContext.RequestServices.GetService<RepositoryHospital>();
            if (repo == null)
                return;

            var idString = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idString, out int empleadoId))
                return;

            if (await repo.TieneSubordinadosAsync(empleadoId))
                context.Succeed(requirement);
        }
    }
}
