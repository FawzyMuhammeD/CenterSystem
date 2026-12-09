using CenterSystem.Application.DTOs;

namespace CenterSystem.Web.ViewModels.Attendance
{
    public class AttendanceIndexViewModel
    {
        public IReadOnlyList<GroupDTO> Groups { get; set; } = [];
        public IReadOnlySet<int> GroupsWithAttendanceToday { get; init; } = new HashSet<int>();
    }
}
