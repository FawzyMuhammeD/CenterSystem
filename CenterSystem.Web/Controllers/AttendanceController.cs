using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CenterSystem.Web.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceController(IAttendanceService attendanceService, IUnitOfWork unitOfWork)
        {
            _attendanceService = attendanceService;
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return RedirectToAction("SelectGroup");
        }
        public async Task<IActionResult> SelectGroup()
        {
            var groups = await _unitOfWork.Groups.GetAllAsync();
            return View(groups);
        }

  
        public async Task<IActionResult> TakeAttendance(int groupId)
        {
            var model = await _attendanceService.GetStudentsByGroupAsync(groupId);
            ViewBag.GroupId = groupId;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> TakeAttendance(List<AttendanceByGroupDTO> model)
        {

            await _attendanceService.TakeAttendanceByGroupAsync(model);
            return RedirectToAction("SelectGroup");
        }

        public IActionResult Edit()
        {
            return View();
        }

        public async Task<IActionResult> EditAttendance(int groupId, DateTime date)
        {
            var model = await _attendanceService.GetAttendanceByDateAsync(groupId, date);

            ViewBag.GroupId = groupId;
            ViewBag.Date = date;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditAttendance(List<AttendanceEditDTO> model)
        {
            await _attendanceService.UpdateAttendanceAsync(model);

            return RedirectToAction("SelectGroup");
        }

        public IActionResult Report()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ReportResult(int groupId, DateTime? startDate, DateTime? endDate)
        {
            var data = await _attendanceService.GetReportAsync(groupId, startDate, endDate);

            return PartialView("_ReportTable", data);
        }
    }
}
