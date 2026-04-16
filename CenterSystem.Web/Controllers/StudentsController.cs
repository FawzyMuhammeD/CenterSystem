using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CenterSystem.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;
     

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
            
        }

        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 5;

            var result = await _studentService.GetPagedAsync(search, page, pageSize);

            ViewBag.Search = search;

            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(StudentDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _studentService.AddAsync(dto);
            return RedirectToAction(nameof(Index));

        }


        public async Task<IActionResult> Edit(int id)
        {
            var students = await _studentService.GetByIdAsync(id);
            if (students == null) return NotFound();
            return View(students);
        }

        [HttpPost]

        public async Task<IActionResult> Edit(StudentDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _studentService.UpdateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var Students = await _studentService.GetByIdAsync(id);
            return View(Students);
        }

        [HttpPost, ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirm(int id)
        {
            await _studentService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            return View(student);
        }


        public async Task<IActionResult> Search(string search, int page = 1)
        {
            int pageSize = 5;

            var result = await _studentService.GetPagedAsync(search, page, pageSize);

            return PartialView("_StudentTable", result);
        }



    }
}
