using CenterSystem.Application.DTOs;

namespace CenterSystem.Web.ViewModels.Attendance
{
    public class AttendanceReportViewModel
    {
        public IReadOnlyList<GroupDTO> Groups { get; set; } = [];

        public int? SelectedGroupId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}