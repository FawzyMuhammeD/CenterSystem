using CenterSystem.Application.DTOs;
using CenterSystem.Domain.Entities;

namespace CenterSystem.Application.Interfaces
{
    public interface ITeacherService
    {
        Task<List<TeacherDTO>> GetAllAsync();
        Task<TeacherDTO?> GetByIdAsync(int id);
        Task AddAsync(CreateTeacherDTO dto);
        Task UpdateAsync(TeacherDTO dto);
        Task DeleteAsync(int id);
    }
}
