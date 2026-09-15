using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class DebtController : Controller
    {
        private readonly IInvoiceService _invoiceService;

        public DebtController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<IActionResult> Index()
        {
            var allInvoices = await _invoiceService.GetAllAsync();

            var unpaid = allInvoices
                .Where(i => i.Status != NhaTroManagement.Models.Entities.InvoiceStatus.DaThuDu
                            && i.Status != NhaTroManagement.Models.Entities.InvoiceStatus.Cancelled)
                .ToList();

            return View(unpaid);
        }
    }
}