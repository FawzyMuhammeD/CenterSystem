using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CenterSystem.Web.Controllers
{
    public class GroupsController : Controller
    {
        private readonly IGroupService _groupService;
        private readonly ITeacherService _teacherService;
        private readonly ISubjectService _subjectService;
        private readonly IStudentService _studentService;

        public GroupsController(
            IGroupService groupService,
            ITeacherService teacherService,
            ISubjectService subjectService,
            IStudentService studentService)
        {
            _groupService = groupService;
            _teacherService = teacherService;
            _subjectService = subjectService;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 10;
            var result = await _groupService.GetPagedAsync(search, page, pageSize);
            ViewBag.Search = search;
            return View(result);
        }

        public async Task<IActionResult> Search(string search, int page = 1)
        {
            int pageSize = 10;
            var result = await _groupService.GetPagedAsync(search, page, pageSize);
            return PartialView("_GroupTable", result);
        }

        public async Task<IActionResult> Details(int id)
        {
            var group = await _groupService.GetByIdAsync(id);
            if (group == null) return NotFound();
            return View(group);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            var allStudents = await _studentService.GetAllStudentAsync();
            ViewBag.AllStudents = allStudents;
            return View(new GroupDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GroupDTO dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _groupService.AddAsync(dto);
                    TempData["Success"] = "تم إضافة المجموعة بنجاح! ✅";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            await PopulateDropdowns();
            var allStudents = await _studentService.GetAllStudentAsync();
            ViewBag.AllStudents = allStudents;
            return View(dto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var group = await _groupService.GetByIdAsync(id);
            if (group == null) return NotFound();

            await PopulateDropdowns();
            var allStudents = await _studentService.GetAllStudentAsync();
            ViewBag.AllStudents = allStudents;
            // group.StudentIds is already populated from GetByIdAsync
            return View(group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GroupDTO dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _groupService.UpdateAsync(dto);
                    TempData["Success"] = "تم تعديل المجموعة بنجاح! ✅";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            await PopulateDropdowns();
            var allStudents = await _studentService.GetAllStudentAsync();
            ViewBag.AllStudents = allStudents;
            return View(dto);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var group = await _groupService.GetByIdAsync(id);
            if (group == null) return NotFound();
            return View(group);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _groupService.DeleteAsync(id);
            TempData["Success"] = "تم حذف المجموعة بنجاح! ✅";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            var teachers = await _teacherService.GetAllAsync();
            var subjects = await _subjectService.GetAllAsync();

            ViewBag.Teachers = new SelectList(teachers, "Id", "Name");
            ViewBag.Subjects = new SelectList(subjects, "Id", "Name");
        }
    }
}
