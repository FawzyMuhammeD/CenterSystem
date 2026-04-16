using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CenterSystem.Application.Interfaces;

namespace CenterSystem.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Dashboard()
        {
            var students = await _unitOfWork.Students.GetAllAsync();

            // 📊 Total
            ViewBag.TotalStudents = students.Count();

            // 📊 Group by Grade
            var grouped = _unitOfWork.Students
                 .GetQueryable()
                 .GroupBy(s => s.Grade)
                 .Select(g => new
                 {
                     Grade = g.Key,
                     Count = g.Count()
                 })
                 .ToList();

            ViewBag.Grades = grouped.Select(x => x.Grade);
            ViewBag.Counts = grouped.Select(x => x.Count);

            return View();
        }
    }
}
