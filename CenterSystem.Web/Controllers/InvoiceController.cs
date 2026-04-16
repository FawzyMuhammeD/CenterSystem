using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;

namespace CenterSystem.Web.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceController(IInvoiceService invoiceService , IUnitOfWork unitOfWork)
        {
            _invoiceService = invoiceService;
            _unitOfWork = unitOfWork;
        }

       
        public async Task<IActionResult> Index()
        {
            var data = await _invoiceService.GetAllAsync();
            return View(data);
        }


        [HttpGet]
        public async Task<IActionResult> Generate()
        {
            var students = await _unitOfWork.Students.GetAllAsync();
            var groups = await _unitOfWork.Groups.GetAllAsync();

            ViewBag.Students = students;
            ViewBag.Groups = groups;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Generate(int studentId, int groupId, DateTime from, DateTime to)
        {
            var invoice = await _invoiceService.GenerateAsync(studentId, groupId, from, to);

            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> PayAjax(PaymentDTO dto)
        {
            await _invoiceService.AddPaymentAsync(dto);

            var invoices = await _invoiceService.GetAllAsync();
            var invoice = invoices.First(i => i.InvoiceId == dto.InvoiceId);

            return Json(new
            {
                remaining = invoice.Remaining,
                paid = invoice.Paid
            });
        }

        public async Task<IActionResult> Print(int id)
        {
            var invoices = await _invoiceService.GetAllAsync();
            var invoice = invoices.First(i => i.InvoiceId == id);

            return new ViewAsPdf("InvoicePdf", invoice)
            {
                FileName = $"Invoice_{id}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4
            };
        }

        [HttpGet]
        public async Task<IActionResult> Preview(int studentId, int groupId, DateTime from, DateTime to)
        {
            var invoice = await _invoiceService.GenerateAsync(studentId, groupId, from, to);

            return Json(new
            {
                total = invoice.Total,
                sessions = invoice.Items.Count,
                items = invoice.Items.Select(i => new
                {
                    description = i.Decription,
                    amount = i.Amount
                })
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateWithPayment(int studentId, int groupId, DateTime from, DateTime to, decimal amount)
        {
            // 1️⃣ Generate Invoice
            var invoice = await _invoiceService.GenerateAsync(studentId, groupId, from, to);

            // 2️⃣ Add Payment
            await _invoiceService.AddPaymentAsync(new PaymentDTO
            {
                InvoiceId = invoice.InvoiceId,
                Amount = amount
            });

            return Json(new
            {
                success = true,
                remaining = invoice.Total - amount
            });
        }
    }
}