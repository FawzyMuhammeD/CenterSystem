using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CenterSystem.Web.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService  )
        {
            _paymentService = paymentService;
             
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Pay([FromBody] CreatePaymentDTO Dto)
        {
            await _paymentService.AddPaymentAsync(Dto);

            return Json(new { Success = true });
        }

        public async Task<IActionResult> History()
        {
            var data = await _paymentService.GetAllAsync();
            return View(data);
        }
    }
}
