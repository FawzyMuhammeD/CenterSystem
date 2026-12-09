using CenterSystem.Application.DTOs;
namespace CenterSystem.Web.ViewModels.Attendance
{
    public class AttendanceFilterViewModel
    {
        public IReadOnlyList<GroupDTO> Groups { get; set; } = [];
        public int? SelectedGroupId { get; set; }

    }
}
