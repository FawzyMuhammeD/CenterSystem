using CenterSystem.Application.DTOs;

namespace CenterSystem.Application.Interfaces
{
    public interface IStudentService 
    {
        Task<IEnumerable<StudentDTO>> GetAllStudentAsync();
        Task<StudentDTO?> GetStudentByIdAsync(int id);
        Task<PagedResult<StudentDTO>> GetPagedAsync(string search, int pageNumber, int pageSize);
        Task CreateStudentAsync(CreateStudentDTO dto);
        Task UpdateStudentAsync(UpdateStudentDTO dto);
        Task DeleteStudentByIdAsync(int id);
        Task<Dictionary<string, int>> GetStudentCountByGradeAsync();
    }
}
