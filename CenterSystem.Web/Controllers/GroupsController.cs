using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.Linq;

namespace CenterSystem.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GroupsController : Controller
    {
        private readonly IGroupService _groupService;
        private readonly IUnitOfWork _unitOfWork;

        public GroupsController(IGroupService groupService, IUnitOfWork unitOfWork)
        {
            _groupService = groupService;
            _unitOfWork = unitOfWork;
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
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GroupDTO dto)
        {
            if (ModelState.IsValid)
            {
                await _groupService.AddAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdowns();
            return View(dto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var group = await _groupService.GetByIdAsync(id);
            if (group == null) return NotFound();

            await PopulateDropdowns();
            return View(group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GroupDTO dto)
        {
            if (ModelState.IsValid)
            {
                await _groupService.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdowns();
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
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            var teachers = await _unitOfWork.Teachers.GetAllAsync();
            var subjects = await _unitOfWork.Subjects.GetAllAsync();

            ViewBag.Teachers = new SelectList(teachers, "Id", "Name");
            ViewBag.Subjects = new SelectList(subjects, "Id", "Name");
        }
    }
}
