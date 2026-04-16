using CenterSystem.Application.DTOs;

namespace CenterSystem.Application.Interfaces
{
    public interface IStudentService 
    {
        Task<IEnumerable<StudentDTO>> GetAllAsync();
        Task<StudentDTO> GetByIdAsync(int id);

        Task<PagedResult<StudentDTO>> GetPagedAsync(string search, int pageNumber, int pageSize);
        Task AddAsync(StudentDTO dto);
        Task UpdateAsync(StudentDTO dto);
        Task DeleteAsync(int id);
    }
}
