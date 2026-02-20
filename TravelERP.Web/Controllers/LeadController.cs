using Microsoft.AspNetCore.Mvc;
using TravelERP.Web.Data.Repositories;
using TravelERP.Web.Infrastructure;
using TravelERP.Web.Models;
using TravelERP.Web.Services;
using TravelERP.Web.ViewModels;

namespace TravelERP.Web.Controllers;

public class LeadController(ILeadRepository leadRepository) : Controller
{
    [Permission(Permissions.ManageLeads)]
    public IActionResult Index() => View(leadRepository.GetLeads());

    [Permission(Permissions.ManageLeads)]
    public IActionResult Create()
    {
        return View(new LeadFormVm { Statuses = leadRepository.GetStatuses().ToList(), Advisors = leadRepository.GetAdvisors().ToList() });
    }

    [HttpPost]
    [Permission(Permissions.ManageLeads)]
    public IActionResult Create(LeadFormVm vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Statuses = leadRepository.GetStatuses().ToList();
            vm.Advisors = leadRepository.GetAdvisors().ToList();
            return View(vm);
        }

        var userId = int.Parse(Request.Headers["X-UserId"].ToString());
        leadRepository.CreateLead(vm.Lead, userId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Permission(Permissions.AssignLeads)]
    public IActionResult Assign(int leadId, int agentUserId, string note)
    {
        var userId = int.Parse(Request.Headers["X-UserId"].ToString());
        leadRepository.AssignLead(leadId, agentUserId, userId, note);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Permission(Permissions.ManageLeadStatus)]
    public IActionResult AddStatus(string name, int sortOrder)
    {
        var userId = int.Parse(Request.Headers["X-UserId"].ToString());
        leadRepository.CreateStatus(name, sortOrder, userId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Permission(Permissions.ManageLeads)]
    public IActionResult AddHistory(LeadHistory history)
    {
        history.ChangedByUserId = int.Parse(Request.Headers["X-UserId"].ToString());
        leadRepository.AddHistory(history);
        return RedirectToAction(nameof(Index));
    }
}
