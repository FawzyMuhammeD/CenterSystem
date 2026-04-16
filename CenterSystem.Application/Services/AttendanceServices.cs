using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CenterSystem.Application.Services
{
    public class AttendanceServices : IAttendanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<AttendanceByGroupDTO>> GetStudentsByGroupAsync(int groupId)
        {
            var students = _unitOfWork.Students
                .GetQueryable()
                .Where(s => s.StudentGroups.Any(g => g.GroupId == groupId)) 

                .Select(s => new AttendanceByGroupDTO
                {
                    StudentId = s.Id,
                    StudentName = s.Name,
                    GroupId = groupId,
                    IsPresent = false
                })
                .ToList();

            return students;
        }

        public async Task TakeAttendanceByGroupAsync(List<AttendanceByGroupDTO> model)
        {
            foreach (var item in model)
            {
                var attendance = new Attendance
                {
                    StudentId = item.StudentId,
                    GroupId = item.GroupId,
                    Date = DateTime.Today,
                    IsPresent = item.IsPresent
                };

                await _unitOfWork.Attendances.AddAsync(attendance);
            }

            await _unitOfWork.CompleteAsync();
        }


        public async Task<List<AttendanceEditDTO>> GetAttendanceByDateAsync(int groupId, DateTime date)
        {
            var data = _unitOfWork.Attendances
                .GetQueryable()
                .Where(a => a.GroupId == groupId && a.Date.Date == date.Date)
                .Select(a => new AttendanceEditDTO
                {
                    AttendanceId = a.Id,
                    StudentId = a.StudentId,
                    StudentName = a.Student.Name,
                    GroupId = a.GroupId,
                    Date = a.Date,
                    IsPresent = a.IsPresent
                })
                .ToList();

            return data;
        }


        public async Task UpdateAttendanceAsync(List<AttendanceEditDTO> model)
        {
            foreach (var item in model)
            {
                var attendance = await _unitOfWork.Attendances.GetByIdAsync(item.AttendanceId);

                if (attendance == null)
                    continue;

                attendance.IsPresent = item.IsPresent;

                _unitOfWork.Attendances.Update(attendance);
            }

            await _unitOfWork.CompleteAsync();
        }


        public async Task<List<AttendanceReportDTO>> GetReportAsync(int groupId, DateTime? startDate, DateTime? endDate)
        {
            var query = _unitOfWork.Attendances
                .GetQueryable()
                .Where(a => a.GroupId == groupId);

            if (startDate.HasValue)
                query = query.Where(a => a.Date >= startDate.Value);

            query = query.Where(a => a.Date <= endDate);

            var result = await query
                .GroupBy(a => new { a.StudentId, a.Student.Name })
                .Select(g => new AttendanceReportDTO
                {
                    StudentId = g.Key.StudentId,
                    StudentName = g.Key.Name,
                    TotalDays = g.Count(),
                    PresentDays = g.Count(x => x.IsPresent)
                })
                .OrderByDescending(x => x.AttendancePercentage)
                .ToListAsync();

            return result;
        }


        //public async Task TakeAttendanceAsync(List<AttendanceDTO> model)
        //{
        //    foreach(var item in model)
        //    {
        //        var attendance = new Attendance
        //        {
        //           StudentId = item.StudentId,
        //            Date = DateTime.Now,
        //            IsPresent = item.IsPresent
        //        };
        //        await _unitOfWork.Attendances.AddAsync(attendance);
        //    }
        //}
    }
}
