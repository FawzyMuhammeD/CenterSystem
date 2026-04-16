using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize]
public class TeachersController : Controller
{
    private readonly ITeacherService _teacherService;
    private readonly IUnitOfWork _unitOfWork;

    public TeachersController(ITeacherService teacherService, IUnitOfWork unitOfWork)
    {
        _teacherService = teacherService;
        _unitOfWork = unitOfWork;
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
    public async Task<IActionResult> Create(TeacherDTO dto)
    {
        await _teacherService.AddAsync(dto);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var data = await _teacherService.GetByIdAsync(id);
        await LoadSubjects();
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(TeacherDTO dto)
    {
        await _teacherService.UpdateAsync(dto);
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _teacherService.DeleteAsync(id);
        return RedirectToAction("Index");
    }

    // 🔥 Dropdown
    private async Task LoadSubjects()
    {
        ViewBag.Subjects = (await _unitOfWork.Subjects.GetAllAsync())
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            });
    }
}