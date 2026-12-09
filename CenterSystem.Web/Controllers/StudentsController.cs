using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CenterSystem.Web.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;


        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;

        }

        public async Task<IActionResult> Index(string search, int page = 1)
        {
            const int pageSize = 10;

            var result = await _studentService.GetPagedAsync(search, page, pageSize);

            ViewBag.Search = search;

            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateStudentDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);
            await _studentService.CreateStudentAsync(dto);
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentService
                .GetStudentByIdAsync(id);
            if (student is null)
                throw new ArgumentNullException("Student not found");
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateStudentDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);
            await _studentService.UpdateStudentAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var Student = await _studentService.GetStudentByIdAsync(id);
            if (Student is null)
                throw new ArgumentNullException("Student not found");
            return View(Student);
        }

        [HttpPost, ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _studentService.DeleteStudentByIdAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student is null)
                return NotFound();
            return View(student);
        }


        [HttpGet]
        public async Task<IActionResult> Search(string search, int page = 1)
        {
            const int pageSize = 10;
            var result = await _studentService.GetPagedAsync(search,page, pageSize);
            return PartialView("_StudentTable", result);
        }



    }
}
