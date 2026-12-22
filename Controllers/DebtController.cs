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
            return View(await _invoiceService.GetDebtorsAsync());
        }
    }
}