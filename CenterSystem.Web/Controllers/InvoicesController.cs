using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CenterSystem.Web.Controllers
{
    public class InvoicesController : Controller

    {
        private readonly IInvoiceService _invoiceService;
        private readonly IStudentService _studentService;
        private readonly IGroupService _groupService;
        private readonly IBillingService _billingService;

        public InvoicesController(
            IInvoiceService invoiceService,
            IStudentService studentService,
            IGroupService groupService,
            IBillingService billingService)
        {
            _invoiceService = invoiceService;
            _studentService = studentService;
            _groupService   = groupService;
            _billingService = billingService;
        }

        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 10;
            var result = await _invoiceService.GetPagedAsync(search, page, pageSize);
            ViewBag.Search = search;
            return View(result);
        }


        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }

        public async Task<IActionResult>Create()
        {
            ViewBag.Students = await _studentService.GetAllStudentAsync();
            ViewBag.Groups = await _groupService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InvoiceDTO dto)
        {
            if (ModelState.IsValid)
            {
                await _invoiceService.AddAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllStudentAsync();
            ViewBag.Groups = await _groupService.GetAllAsync();
            return View(dto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            ViewBag.Students = await _studentService.GetAllStudentAsync();
            ViewBag.Groups = await _groupService.GetAllAsync();
            return View(invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(InvoiceDTO dto)
        {
            if (ModelState.IsValid)
            {
                await _invoiceService.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = await _studentService.GetAllStudentAsync();
            ViewBag.Groups = await _groupService.GetAllAsync();
            return View(dto);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _invoiceService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Search(string search, int page = 1)
        {
            int pageSize = 10;
            var result = await _invoiceService.GetPagedAsync(search, page, pageSize);
            return PartialView("_InvoiceTable", result);
        }

      
    }
}
