using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CenterSystem.Application.Services
{
    public class GroupService : IGroupService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GroupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<GroupDTO>> GetAllAsync()
        {
            return await _unitOfWork.Groups
                .GetQueryable()
                .Select(g => new GroupDTO
                {
                    Id = g.Id,
                    Name = g.Name,
                    TeacherId = g.TeacherId,
                    TeacherName = g.Teacher != null ? g.Teacher.Name : string.Empty,
                    SubjectId = g.SubjectId,
                    SubjectName = g.Subject != null ? g.Subject.Name : string.Empty,
                    Price = g.Price,
                    MaxStudents = g.MaxStudents,
                    PricePerSession = g.PricePerSession,
                    MonthlyFee = g.MonthlyFee,
                    BillingType = g.BillingType,
                    StudentCount = g.StudentGroups.Count
                }).ToListAsync();
        }

        public async Task<GroupDTO> GetByIdAsync(int id)
        {
            var group = await _unitOfWork.Groups
                .GetQueryable()
                .Include(g => g.Teacher)
                .Include(g => g.Subject)
                .Include(g => g.StudentGroups)
                    .ThenInclude(sg => sg.Student)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group is null)
                throw new Exception("Group Not Found");

            return new GroupDTO
            {
                Id = group.Id,
                Name = group.Name,
                TeacherId = group.Teacher != null ? group.Teacher.Id : 0,
                TeacherName = group.Teacher != null ? group.Teacher.Name : string.Empty,
                SubjectId = group.Subject != null ? group.Subject.Id : 0,
                SubjectName = group.Subject != null ? group.Subject.Name : string.Empty,
                Price = group.Price,
                MaxStudents = group.MaxStudents,
                PricePerSession = group.PricePerSession,
                MonthlyFee = group.MonthlyFee,
                BillingType = group.BillingType,
                StudentCount = group.StudentGroups.Count,
                StudentIds = group.StudentGroups.Select(sg => sg.StudentId).ToList(),
                Students = group.StudentGroups
                    .Where(sg => sg.Student != null)
                    .Select(sg => new StudentDTO
                    {
                        Id = sg.Student!.Id,
                        Name = sg.Student.Name,
                        Phone = sg.Student.Phone,
                        ParentPhone = sg.Student.ParentPhone,
                        Grade = sg.Student.Grade
                    }).ToList()
            };
        }

        public async Task<PagedResult<GroupDTO>> GetPagedAsync(string search, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.Groups.GetQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(g =>
                    g.Name.Contains(search) ||
                    (g.Teacher != null && g.Teacher.Name.Contains(search)) ||
                    (g.Subject != null && g.Subject.Name.Contains(search)));

            var totalCount = await query.CountAsync();

            var items = await query
                .AsNoTracking()
                .OrderByDescending(g => g.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new GroupDTO
                {
                    Id = g.Id,
                    Name = g.Name,
                    TeacherId = g.TeacherId,
                    TeacherName = g.Teacher != null ? g.Teacher.Name : string.Empty,
                    SubjectId = g.SubjectId,
                    SubjectName = g.Subject != null ? g.Subject.Name : string.Empty,
                    MaxStudents = g.MaxStudents,
                    Price = g.Price,
                    MonthlyFee = g.MonthlyFee,
                    BillingType = g.BillingType,
                    PricePerSession = g.PricePerSession,
                    StudentCount = g.StudentGroups.Count
                })
                .ToListAsync();

            return new PagedResult<GroupDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task AddAsync(GroupDTO dto)
        {
            var exist = await _unitOfWork.Groups
                .GetQueryable()
                .AnyAsync(e => e.Name == dto.Name);

            if (exist)
                throw new Exception("Group Already Exist With This Name");

            var group = new Group
            {
                Name = dto.Name,
                TeacherId = dto.TeacherId,
                SubjectId = dto.SubjectId,
                Price = dto.Price,
                MaxStudents = dto.MaxStudents,
                PricePerSession = dto.PricePerSession,
                MonthlyFee = dto.MonthlyFee,
                BillingType = dto.BillingType,
                Schedules = new List<Schedule>(),
                Attendances = new List<Attendance>(),
                Payments = new List<Payment>()
            };

            await _unitOfWork.Groups.AddAsync(group);
            await _unitOfWork.CompleteAsync();

            // Add StudentGroup records for each selected student
            if (dto.StudentIds != null && dto.StudentIds.Any())
            {
                foreach (var studentId in dto.StudentIds)
                {
                    var sg = new StudentGroup
                    {
                        GroupId = group.Id,
                        StudentId = studentId,
                        JoinedAt = DateTime.Now,
                        Payments = new List<Payment>()
                    };
                    await _unitOfWork.StudentGroups.AddAsync(sg);
                }
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task UpdateAsync(GroupDTO dto)
        {
            var group = await _unitOfWork.Groups.GetByIdAsync(dto.Id);

            if (group is null)
                throw new Exception("Group not found");

            group.Name = dto.Name;
            group.TeacherId = dto.TeacherId;
            group.SubjectId = dto.SubjectId;
            group.Price = dto.Price;
            group.MaxStudents = dto.MaxStudents;
            group.PricePerSession = dto.PricePerSession;
            group.MonthlyFee = dto.MonthlyFee;
            group.BillingType = dto.BillingType;

            _unitOfWork.Groups.Update(group);

            // Reconcile student enrollments
            var selectedIds = dto.StudentIds ?? new List<int>();
            var existing = await _unitOfWork.StudentGroups
                .GetQueryable()
                .Where(sg => sg.GroupId == dto.Id)
                .ToListAsync();

            // Remove students who were deselected
            foreach (var sg in existing)
            {
                if (!selectedIds.Contains(sg.StudentId))
                    _unitOfWork.StudentGroups.Delete(sg);
            }

            // Add newly selected students
            var existingStudentIds = existing.Select(sg => sg.StudentId).ToList();
            foreach (var studentId in selectedIds)
            {
                if (!existingStudentIds.Contains(studentId))
                {
                    var sg = new StudentGroup
                    {
                        GroupId = dto.Id,
                        StudentId = studentId,
                        JoinedAt = DateTime.Now,
                        Payments = new List<Payment>()
                    };
                    await _unitOfWork.StudentGroups.AddAsync(sg);
                }
            }

            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var group = await _unitOfWork.Groups.GetByIdAsync(id);

            if (group == null)
                throw new Exception("Group not found");

            _unitOfWork.Groups.Delete(group);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<StudentDTO>> GetStudentsByGroupAsync(int groupId)
        {
            return await _unitOfWork.StudentGroups
                .GetQueryable()
                .Where(sg => sg.GroupId == groupId && sg.Student != null)
                .Select(sg => new StudentDTO
                {
                    Id = sg.Student!.Id,
                    Name = sg.Student.Name,
                    Phone = sg.Student.Phone,
                    ParentPhone = sg.Student.ParentPhone,
                    Grade = sg.Student.Grade
                })
                .ToListAsync();
        }
    }
}
