using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CenterSystem.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<AttendanceByGroupDTO>> GetStudentsByGroupForDateAsync(int groupId, DateTime date)
        {

            var fromDate = date.Date;
            var toDate = fromDate.AddDays(1);
            var students = await _unitOfWork.Students
                .GetQueryable()
                .Where(s => s.StudentGroups.Any(sg => sg.GroupId == groupId))
                .Select(s => new
                {
                    s.Id,
                    s.Name
                }).ToListAsync();

            if (students.Count == 0)
                return [];
            var studentIds = students
                .Select(s => s.Id)
                .ToList();

            var existingRecords = await _unitOfWork.Attendances
                .GetQueryable()
                .Where(a =>
                a.GroupId == groupId &&
                a.Date >= fromDate &&
                a.Date < toDate &&
                studentIds.Contains(a.StudentId))
                .ToDictionaryAsync(
                a => a.StudentId, a => a.IsPresent
                );
            return students
                .Select(student => new AttendanceByGroupDTO
                {
                    StudentId = student.Id,
                    StudentName = student.Name,
                    GroupId = groupId,

                    IsPresent =
                    existingRecords.TryGetValue(
                        student.Id,
                        out var isPresent
                        ) && isPresent

                }).ToList();


            #region Old Mapping
            //var targetDate = date.Date;

            //// Load students in this group
            //var students = await _unitOfWork.Students
            //    .GetQueryable()
            //    .Where(s => s.StudentGroups.Any(sg => sg.GroupId == groupId))
            //    .Select(s => new { s.Id, s.Name })
            //    .ToListAsync();

            //if (!students.Any())
            //    return new List<AttendanceByGroupDTO>();

            //// Load any existing attendance records for this group + date
            //var studentIds = students.Select(s => s.Id).ToList();
            //var existingRecords = await _unitOfWork.Attendances
            //    .GetQueryable()
            //    .Where(a => a.GroupId == groupId
            //             && a.Date.Date == targetDate
            //             && studentIds.Contains(a.StudentId))
            //    .ToDictionaryAsync(a => a.StudentId, a => a.IsPresent);

            //return students.Select(s => new AttendanceByGroupDTO
            //{
            //    StudentId  = s.Id,
            //    StudentName = s.Name,
            //    GroupId    = groupId,
            //    IsPresent  = existingRecords.TryGetValue(s.Id, out var present) && present
            //}).ToList(); 
            #endregion
        }
        public async Task TakeAttendanceByGroupAsync(List<AttendanceByGroupDTO> model, DateTime date)

        {
            if (model is null || model.Count == 0)
                return;

            var targetDate = date.Date;
            var nextDate = targetDate.AddDays(1);

            var groupIds = model
                .Select(x => x.GroupId)
                .Distinct()
                .ToList();

            if (groupIds.Count != 1)
            {
                throw new InvalidOperationException("All attendance record must belong to the same group.");
            }
            var groupId = groupIds[0];

            var studentIds = model
                .Select(x => x.StudentId)
                .Distinct()
                .ToList();

            if (studentIds.Count != model.Count)
            {
                throw new InvalidOperationException("Duplicate Students were Found in the Attendance date.");
            }
            var validstudentIds = await _unitOfWork.Students
                .GetQueryable()
                .Where(s => studentIds.Contains(s.Id) &&
                s.StudentGroups.Any(sg => sg.GroupId == groupId))
                .Select(s => s.Id)
                .ToListAsync();

            if (validstudentIds.Count != studentIds.Count)
            {
                throw new InvalidOperationException("One Or More Students do not belong to the selected group.");
            }
            var existingRecords = await _unitOfWork.Attendances
                .GetQueryable()
                .Where(a =>
                a.GroupId == groupId &&
                a.Date >= targetDate &&
                a.Date < nextDate &&
                studentIds.Contains(a.StudentId))
                .ToDictionaryAsync(a => a.StudentId);

            foreach (var item in model)
            {
                if (existingRecords.TryGetValue(
                    item.StudentId, out var existingAttendance))
                    existingAttendance.IsPresent = item.IsPresent;

                else
                {
                    var attendance = new Attendance
                    {
                        StudentId = item.StudentId,
                        GroupId = item.GroupId,
                        Date = targetDate,
                        IsPresent = item.IsPresent,
                    };

                    await _unitOfWork.Attendances.AddAsync(attendance);
                }
            }

            await _unitOfWork.CompleteAsync();

            #region Old_Mapping
            //if (model == null || !model.Any())
            //    return;

            //var targetDate = date.Date;

            //foreach (var item in model)
            //{
            //    var existing = await _unitOfWork.Attendances
            //        .GetQueryable()
            //        .FirstOrDefaultAsync(a => a.StudentId == item.StudentId
            //                               && a.GroupId == item.GroupId
            //                               && a.Date.Date == targetDate);

            //    if (existing != null)
            //    {
            //        existing.IsPresent = item.IsPresent;
            //        _unitOfWork.Attendances.Update(existing);
            //    }
            //    else
            //    {
            //        var attendance = new Attendance
            //        {
            //            StudentId = item.StudentId,
            //            GroupId = item.GroupId,
            //            Date = targetDate,
            //            IsPresent = item.IsPresent
            //        };
            //        await _unitOfWork.Attendances.AddAsync(attendance);
            //    }
            //}

            //await _unitOfWork.CompleteAsync(); 
            #endregion
        }

        public async Task<List<AttendanceEditDTO>> GetAttendanceByDateAsync(int groupId, DateTime date)
        {
            var forDate = date.Date;
            var todate = forDate.AddDays(1);

            return await _unitOfWork.Attendances
                .GetQueryable()
                .Where(a =>
                a.GroupId == groupId &&
                a.Date >= forDate &&
                a.Date < todate)
                .Select(a => new AttendanceEditDTO
                {
                    AttendanceId = a.Id,
                    StudentId = a.StudentId,
                    StudentName = a.Student != null ? a.Student.Name : string.Empty,
                    GroupId = a.GroupId,
                    Date = a.Date,
                    IsPresent = a.IsPresent
                })
                .OrderBy(a => a.StudentName)
                .ToListAsync();
        }

        public async Task UpdateAttendanceAsync(List<AttendanceEditDTO> model)
        {
            if (model == null || model.Count == 0)
                return;

            var attendanceIds = model.
               Select(x => x.AttendanceId)
               .Distinct()
               .ToList();
            if (attendanceIds.Count != model.Count)
            {
                throw new InvalidOperationException("Duplicate Attendance Records were Found.");
            }

            var existingRecords = await _unitOfWork.Attendances
                .GetQueryable()
                .Where(a => attendanceIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id);


            foreach (var item in model)
            {
                if (!existingRecords.TryGetValue(
                    item.AttendanceId, out var attendance))
                {
                    throw new KeyNotFoundException($"Attendance Record {item.AttendanceId} Was Not Found ");
                }

                if (attendance.StudentId != item.StudentId ||
                    attendance.GroupId != item.GroupId ||
                    attendance.Date.Date != item.Date.Date)
                {
                    throw new InvalidOperationException("Attendance Date Is Invalid Try Again");
                }
                attendance.IsPresent = item.IsPresent;

                await _unitOfWork.CompleteAsync();
            }

        }
        public async Task<List<AttendanceReportDTO>> GetReportAsync(int groupId, DateTime? startDate, DateTime? endDate)
        {
            var query = _unitOfWork.Attendances
                .GetQueryable()
                .Where(a => a.GroupId == groupId);

            if (startDate.HasValue)
            {
                var formDate = startDate.Value.Date;
                query = query.Where(a => a.Date >= formDate);
            }

            if (endDate.HasValue)
            {
                var toDateExclusive = endDate.Value.Date.AddDays(1);
                query = query.Where(a => a.Date < toDateExclusive);

            }

            var result = await query
                .GroupBy(a => new
                {
                    a.StudentId,
                    StudentName = a.Student != null ? a.Student.Name : string.Empty
                })
                .Select(g => new AttendanceReportDTO
                {
                    StudentId = g.Key.StudentId,
                    StudentName = g.Key.StudentName,
                    TotalDays = g.Count(),
                    PresentDays = g.Count(x => x.IsPresent)
                })
                .ToListAsync();
            return result
                .OrderByDescending(x => x.AttendancePercentage)
                .ToList();

        }

        public async Task<List<int>> GetGroupsWithAttendanceOnDateAsync(DateTime date)
        {
            var formDate = date.Date;
            var toDate = formDate.AddDays(1);
            return await _unitOfWork.Attendances
                .GetQueryable()
                .Where(a => a.Date >= formDate &&
                a.Date < toDate)
                .Select(a => a.GroupId)
                .Distinct()
                .ToListAsync();
        }
    }
}
