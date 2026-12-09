using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CenterSystem.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _dashboardService.GetDataAsync();
            return View(data);
        }

        public async Task<IActionResult> GetDashboardData()
        {
            var data = await _dashboardService.GetDataAsync();
            return Json(data);
        }

        
    }
}

