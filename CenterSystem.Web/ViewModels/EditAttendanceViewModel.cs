using CenterSystem.Application.DTOs;
namespace CenterSystem.Web.ViewModels.Attendance
{
    public class EditAttendanceViewModel
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public List<AttendanceEditDTO> Students { get; set; } = [];

    }
}
