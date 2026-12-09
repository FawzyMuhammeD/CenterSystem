using CenterSystem.Application.DTOs;

namespace CenterSystem.Application.Interfaces
{
    public interface IAttendanceService
    {
        /// <summary>
        /// Returns students in the group, with IsPresent pre-populated from any existing record for that date.
        /// </summary>
        Task<List<AttendanceByGroupDTO>> GetStudentsByGroupForDateAsync(int groupId, DateTime date);

        /// <summary>
        /// Saves (upserts) attendance for the given date. Date comes from caller (not hardcoded to today).
        /// </summary>
        Task TakeAttendanceByGroupAsync(List<AttendanceByGroupDTO> model, DateTime date);

        Task<List<AttendanceEditDTO>> GetAttendanceByDateAsync(int groupId, DateTime date);

        Task<List<AttendanceReportDTO>> GetReportAsync(int groupId, DateTime? startDate, DateTime? endDate);

        Task UpdateAttendanceAsync(List<AttendanceEditDTO> model);

        Task<List<int>> GetGroupsWithAttendanceOnDateAsync(DateTime date);
    }
}
