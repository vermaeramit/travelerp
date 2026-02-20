using Microsoft.AspNetCore.Mvc;
using TravelERP.Web.Data.Repositories;

namespace TravelERP.Web.Controllers;

public class DashboardController(IDashboardRepository repository) : Controller
{
    public IActionResult Index()
    {
        var role = Request.Headers["X-Role"].ToString();
        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            return View("Admin", repository.GetAdminMetrics());
        if (role.Equals("Accounts", StringComparison.OrdinalIgnoreCase))
            return View("Accounts", repository.GetAccountsMetrics());

        var userId = int.TryParse(Request.Headers["X-UserId"], out var id) ? id : 0;
        return View("Agent", repository.GetAgentMetrics(userId));
    }
}
