using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

//Done
public class TeacherService : ITeacherService
{
    private readonly IUnitOfWork _unitOfWork;

    public TeacherService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<TeacherDTO>> GetAllAsync()
    {
        return await _unitOfWork.Teachers
            .GetQueryable()
            .Select(t => new TeacherDTO
            {
                Id = t.Id,
                Name = t.Name,
                Phone = t.Phone ?? string.Empty,
                SubjectId = t.SubjectId,
                SubjectName = t.Subject!.Name ?? string.Empty,
                GroupsCount = t.Groups.Count()
            })
            .ToListAsync();
    }

    public async Task<TeacherDTO?> GetByIdAsync(int id)
    {
        return await _unitOfWork.Teachers
            .GetQueryable()
            .Where(t => t.Id == id)
            .Select(t => new TeacherDTO
            {
                Id = t.Id,
                Name = t.Name,
                Phone = t.Phone,
                SubjectId = t.SubjectId,
                SubjectName = t.Subject!.Name,
                GroupsCount = t.Groups.Count()
            })
      .FirstOrDefaultAsync();


        #region OoO
        //var teacher = await _unitOfWork.Teachers
        //     .GetByIdAsync(id);

        //if (teacher is null)
        //    throw new KeyNotFoundException("Teacher not found");

        //return new TeacherDTO
        //{
        //    Id = teacher.Id,
        //    Name = teacher.Name,
        //    Phone = teacher.Phone,
        //    SubjectId = teacher.SubjectId,
        //    SubjectName = teacher.Subject?.Name ?? string.Empty, ProfitPercentage = teacher.
        //    ProfitPercentage = teacher.ProfitPercentage,
        //    GroupsCount = teacher.Groups.Count()
        //};
        #endregion
    }

    public async Task AddAsync(CreateTeacherDTO dto)
    {
        var exist = await _unitOfWork.Teachers
            .GetQueryable()
            .AnyAsync(t => t.Phone == dto.Phone);
        if (exist)
            throw new ArgumentException("Teacher with the same phone number already exists");

        var subject = await _unitOfWork.Subjects
            .GetByIdAsync(dto.SubjectId);

        if (subject is null)
            throw new KeyNotFoundException("Subject not found");

        var teacher = new Teacher
        {
            Name = dto.Name,
            Phone = dto.Phone,
            SubjectId = dto.SubjectId,
            GroupsCount = 0
        };

        await _unitOfWork.Teachers.AddAsync(teacher);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateAsync(TeacherDTO dto)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(dto.Id);

        if (teacher is null)
            throw new InvalidOperationException("Teacher not found");

        teacher.Name = dto.Name;
        teacher.Phone = dto.Phone;
        teacher.SubjectId = dto.SubjectId;

        _unitOfWork.Teachers.Update(teacher);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var teacher = await _unitOfWork.Teachers
            .GetByIdAsync(id);

        if (teacher is null)
            throw new KeyNotFoundException("Teacher not found");

        _unitOfWork.Teachers.Delete(teacher);
        await _unitOfWork.CompleteAsync();
    }

    public async Task<List<TeacherRevenueDTO>> GetTeachersRevenueAsync()
    {
        return await _unitOfWork.Teachers
            .GetQueryable()
            .Select(t => new TeacherRevenueDTO
            {
                TeacherId = t.Id,
                TeacherName = t.Name,

                GroupsCount = t.Groups.Count(),

                StudentsCount = t.Groups
                    .SelectMany(g => g.StudentGroups)
                    .Count(),

                TotalRevenue = t.Groups
                    .SelectMany(g => g.StudentGroups)
                    .SelectMany(sg => sg.Payments)
                    .Sum(p => (decimal?)p.Amount) ?? 0,

                //TeacherProfit = (
                //    t.Groups
                //    .SelectMany(g => g.StudentGroups)
                //    .SelectMany(sg => sg.Payments)
                //    .Sum(p => (decimal?)p.Amount) ?? 0
                //) * t.ProfitPercentage / 100
            })
            .ToListAsync();
    }
}