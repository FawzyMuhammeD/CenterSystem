using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Application.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CenterSystem.Web.Controllers
{
    public class SchedulesController : Controller
    {
        private readonly IScheduleService _scheduleService;
        private readonly IGroupService _groupService;

        public SchedulesController(IScheduleService scheduleService, IGroupService groupService)
        {
            _scheduleService = scheduleService;
            _groupService = groupService;
        }

        public async Task<IActionResult> Index()
        {
            var schedules = await _scheduleService.GetAllSchedulesAsync();
            return View(schedules);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateScheduleDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(dto);
            }

            await _scheduleService.CreateScheduleAsync(dto);
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Edit(int id)
        {
            var schedule = await _scheduleService.GetScheduleByIdAsync(id);

            await PopulateDropdowns();
            return View(schedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateScheduleDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(dto);
            }
            await _scheduleService.UpdateSchedulesAsync(dto);
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int id)
        {
            var schedule = await _scheduleService.GetScheduleByIdAsync(id);

            await PopulateDropdowns();
            return View(schedule);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _scheduleService.DeleteSchedulesAsync(id);
            return RedirectToAction(nameof(Index));

        }

        private async Task PopulateDropdowns()
        {
            var groups = await _groupService.GetAllAsync();
            ViewBag.Groups = new SelectList(groups, "Id", "Name");

            var days = Enum.GetValues(typeof(DayOfWeek))
                           .Cast<DayOfWeek>()
                           .Select(d => new { Value = (int)d, Name = DayHelper.GetArabicDayName(d) })
                           .ToList();
            ViewBag.Days = new SelectList(days, "Value", "Name");
        }


    }
}
