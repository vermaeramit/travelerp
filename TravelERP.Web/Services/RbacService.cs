using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TravelERP.Web.Data.Repositories;

namespace TravelERP.Web.Services;

public interface IRbacService
{
    bool HasPermission(int userId, string permissionCode);
}

public class RbacService(IRbacRepository repository) : IRbacService
{
    public bool HasPermission(int userId, string permissionCode) => repository.HasPermission(userId, permissionCode);
}

public class PermissionAttribute(string permissionCode) : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var userIdRaw = http.Request.Headers["X-UserId"].ToString();
        if (!int.TryParse(userIdRaw, out var userId))
        {
            context.Result = new ForbidResult();
            return;
        }

        var service = http.RequestServices.GetRequiredService<IRbacService>();
        if (!service.HasPermission(userId, permissionCode))
        {
            context.Result = new ForbidResult();
            return;
        }

        base.OnActionExecuting(context);
    }
}
