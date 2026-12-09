using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class TeachersController : Controller
{
    private readonly ITeacherService _teacherService;
    private readonly ISubjectService _subjectService;

    public TeachersController(ITeacherService teacherService, ISubjectService subjectService)
    {
        _teacherService = teacherService;
        _subjectService = subjectService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _teacherService.GetAllAsync();
        return View(data);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSubjects();
        return View();
    }   

    [HttpPost]
    public async Task<IActionResult> Create(CreateTeacherDTO dto)
    {
        if (ModelState.IsValid)
        {
            await _teacherService.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        await LoadSubjects();
        return View(dto);
        }

    public async Task<IActionResult> Edit(int id)
    {
        var data = await _teacherService
            .GetByIdAsync(id);
        await LoadSubjects();
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(TeacherDTO dto)
    {
        await _teacherService.UpdateAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var teacher = await _teacherService.GetByIdAsync(id);
        await LoadSubjects();
        return View(teacher);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _teacherService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // تحميل المواد
    private async Task LoadSubjects()
    {
        ViewBag.Subjects = (await _subjectService.GetAllAsync())
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            });
    }
}