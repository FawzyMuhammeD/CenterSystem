using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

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
                Phone = t.Phone,

                SubjectId = t.SubjectId,
                SubjectName = t.Subject.Name,

                ProfitPercentage = t.ProfitPercentage,

                GroupsCount = t.Groups.Count()
            })
            .ToListAsync();
    }

    public async Task<TeacherDTO> GetByIdAsync(int id)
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
                ProfitPercentage = t.ProfitPercentage
            })
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(TeacherDTO dto)
    {
        var teacher = new Teacher
        {
            Name = dto.Name,
            Phone = dto.Phone,
            SubjectId = dto.SubjectId,
            ProfitPercentage = dto.ProfitPercentage
        };

        await _unitOfWork.Teachers.AddAsync(teacher);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateAsync(TeacherDTO dto)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(dto.Id);

        teacher.Name = dto.Name;
        teacher.Phone = dto.Phone;
        teacher.SubjectId = dto.SubjectId;
        teacher.ProfitPercentage = dto.ProfitPercentage;

        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(id);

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

                TeacherProfit = (
                    t.Groups
                    .SelectMany(g => g.StudentGroups)
                    .SelectMany(sg => sg.Payments)
                    .Sum(p => (decimal?)p.Amount) ?? 0
                ) * t.ProfitPercentage / 100
            })
            .ToListAsync();
    }
}