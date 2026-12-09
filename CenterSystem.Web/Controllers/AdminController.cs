using Microsoft.AspNetCore.Mvc;
using CenterSystem.Application.Interfaces;

namespace CenterSystem.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly IStudentService _studentService;

        public AdminController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var studentCountsByGrade = await _studentService.GetStudentCountByGradeAsync();

            ViewBag.TotalStudents = studentCountsByGrade.Values.Sum();
            ViewBag.Grades = studentCountsByGrade.Keys;
            ViewBag.Counts = studentCountsByGrade.Values;

            return View();
        }
    }
}
