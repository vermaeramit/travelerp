using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelERP.Web.Data.Repositories;
using TravelERP.Web.Infrastructure;
using TravelERP.Web.Services;
using TravelERP.Web.ViewModels;

namespace TravelERP.Web.Controllers;

public class QuotationController(IQuotationRepository quotationRepository, ILeadRepository leadRepository) : Controller
{
    [Permission(Permissions.BuildQuotation)]
    public IActionResult Create(Guid leadToken)
    {
        var lead = leadRepository.GetByToken(leadToken);
        if (lead is null) return NotFound();
        return View(new QuotationBuilderVm { Lead = lead, Quotation = { LeadId = lead.LeadId } });
    }

    [HttpPost]
    [Permission(Permissions.BuildQuotation)]
    public IActionResult Create(QuotationBuilderVm vm)
    {
        var userId = int.Parse(Request.Headers["X-UserId"].ToString());
        var id = quotationRepository.Create(vm, userId);
        TempData["msg"] = $"Quotation created with Id {id}";
        return RedirectToAction("Index", "Lead");
    }

    [AllowAnonymous]
    [HttpGet("quote/{token:guid}")]
    public IActionResult PublicView(Guid token)
    {
        var vm = quotationRepository.GetByToken(token);
        if (vm is null) return NotFound();
        return View("PublicView", vm);
    }

    [AllowAnonymous]
    [HttpGet("quote/{token:guid}/pdf")]
    public IActionResult Pdf(Guid token)
    {
        return Content($"PDF generation placeholder for quotation {token}");
    }
}
