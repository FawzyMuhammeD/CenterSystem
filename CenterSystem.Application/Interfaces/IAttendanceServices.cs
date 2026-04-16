using CenterSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.Interfaces
{
    public interface IAttendanceService
    {
        Task<List<AttendanceByGroupDTO>> GetStudentsByGroupAsync(int groupId);
        Task TakeAttendanceByGroupAsync(List<AttendanceByGroupDTO> model);
        Task<List<AttendanceEditDTO>> GetAttendanceByDateAsync(int groupId, DateTime date);
        Task<List<AttendanceReportDTO>> GetReportAsync(int groupId, DateTime? startDate, DateTime? endDate);
        Task UpdateAttendanceAsync(List<AttendanceEditDTO> model);
    }
}
