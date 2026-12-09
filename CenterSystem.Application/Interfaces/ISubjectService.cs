using CenterSystem.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CenterSystem.Application.Interfaces
{
    public interface ISubjectService
    {
        Task<IEnumerable<SubjectDTO>> GetAllAsync();
        Task<SubjectDTO> GetByIdAsync(int id);
        Task<PagedResult<SubjectDTO>> GetPagedAsync(string search, int pageNumber, int pageSize);
        Task AddAsync(SubjectDTO dto);
        Task UpdateAsync(SubjectDTO dto);
        Task DeleteAsync(int id);
    }
}
