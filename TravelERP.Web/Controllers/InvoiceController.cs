using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelERP.Web.Data.Repositories;
using TravelERP.Web.Infrastructure;
using TravelERP.Web.Services;

namespace TravelERP.Web.Controllers;

public class InvoiceController(IInvoiceRepository invoiceRepository) : Controller
{
    [HttpPost]
    [Permission(Permissions.CreateInvoice)]
    public IActionResult CreateFromQuotation(int quotationId, decimal totalAmount)
    {
        var userId = int.Parse(Request.Headers["X-UserId"].ToString());
        var id = invoiceRepository.CreateFromQuotation(quotationId, totalAmount, userId);
        TempData["msg"] = $"Invoice created with Id {id}";
        return RedirectToAction("Index", "Lead");
    }

    [AllowAnonymous]
    [HttpGet("invoice/{token:guid}")]
    public IActionResult PublicView(Guid token)
    {
        var vm = invoiceRepository.GetByToken(token);
        if (vm is null) return NotFound();
        return View(vm);
    }

    [HttpPost("invoice/{token:guid}/payment")]
    [AllowAnonymous]
    public IActionResult PaymentGatewayPlaceholder(Guid token, decimal amount)
    {
        return Ok(new { Message = "Payment gateway placeholder", Token = token, Amount = amount });
    }

    [Permission(Permissions.ManagePayments)]
    [HttpPost]
    public IActionResult AddPayment(int invoiceId, decimal amount, string mode, string notes)
    {
        var userId = int.Parse(Request.Headers["X-UserId"].ToString());
        invoiceRepository.AddPayment(invoiceId, amount, mode, notes, userId);
        return RedirectToAction("Index", "Dashboard");
    }

    [AllowAnonymous]
    [HttpGet("invoice/{token:guid}/pdf")]
    public IActionResult Pdf(Guid token) => Content($"PDF generation placeholder for invoice {token}");
}
