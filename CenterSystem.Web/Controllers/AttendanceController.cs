using CenterSystem.Application.Interfaces;
using CenterSystem.Web.ViewModels.Attendance;
using Microsoft.AspNetCore.Mvc;

namespace CenterSystem.Web.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IGroupService _groupService;

        public AttendanceController(IAttendanceService attendanceService, IGroupService groupService)
        {
            _attendanceService = attendanceService;
            _groupService = groupService;
        }

        public async Task<IActionResult> Index()
        {
            var groups = await _groupService.GetAllAsync();
            var today = DateTime.Today;
            var groupsWithAttendanceToday = await _attendanceService.GetGroupsWithAttendanceOnDateAsync(today);

            var model = new AttendanceIndexViewModel
            {
                Groups = groups.ToList(),
                GroupsWithAttendanceToday = groupsWithAttendanceToday.ToHashSet()
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> TakeAttendance(int groupId)
        {
            var group = await _groupService.GetByIdAsync(groupId);
            if (group is null)
                return NotFound();

            var today = DateTime.Today;
            var students = await _attendanceService.GetStudentsByGroupForDateAsync(groupId, today);

            var model = new TakeAttendanceViewModel
            {
                GroupId = groupId,
                GroupName = group.Name,
                TeacherName = group.TeacherName,
                SubjectName = group.SubjectName,
                Date = today,
                Students = students.ToList()
            };

            if (!model.Students.Any())
                ModelState.AddModelError(string.Empty, "لا يوجد طلاب في هذه المجموعة.");
           
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TakeAttendance(TakeAttendanceViewModel model)
        {
            if(!ModelState.IsValid)
                return View(model);
            
            await _attendanceService.TakeAttendanceByGroupAsync
                (
                model.Students,
                model.Date
                );

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? groupId)
        {
            var groups = await _groupService.GetAllAsync();
            
            var model = new AttendanceFilterViewModel
            {
                Groups = groups.ToList(),
                SelectedGroupId = groupId
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditAttendance(int groupId, DateTime? date)
        {
            var groups = await _groupService.GetByIdAsync(groupId);
            if (groups is null)
                return NotFound();

            var targetdate = date?.Date ?? DateTime.Today;

            var attendance = await _attendanceService.GetAttendanceByDateAsync(groupId, targetdate);

            var model = new EditAttendanceViewModel
            {
                GroupId = groupId,
                GroupName = groups.Name,
                TeacherName = groups.TeacherName,
                SubjectName = groups.SubjectName,
                Date = targetdate,
                Students = attendance.ToList()
            };

            if (!model.Students.Any())
                ModelState.AddModelError(string.Empty, "لا يوجد سجل حضور لهذا اليوم.");
     
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAttendance(EditAttendanceViewModel model)
        {
            if(!ModelState.IsValid)
                return View(model);
            
            await _attendanceService.UpdateAttendanceAsync(model.Students);
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Report(int? groupId)
        {
            var groups = await _groupService.GetAllAsync();
            var model = new AttendanceReportViewModel
            {
                Groups = groups.ToList(),
                SelectedGroupId = groupId
            };
            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> ReportResult(int groupId, DateTime? startDate, DateTime? endDate)
        {
          var data = await _attendanceService.GetReportAsync(groupId, startDate, endDate);
            return PartialView("_ReportResult", data);
        }
    }
}
