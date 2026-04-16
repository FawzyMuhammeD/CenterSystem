using CenterSystem.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CenterSystem.Application.Interfaces
{
    public interface IGroupService
    {
        Task<IEnumerable<GroupDTO>> GetAllAsync();
        Task<GroupDTO> GetByIdAsync(int id);
        Task<PagedResult<GroupDTO>> GetPagedAsync(string search, int pageNumber, int pageSize);
        Task AddAsync(GroupDTO dto);
        Task UpdateAsync(GroupDTO dto);
        Task DeleteAsync(int id);
    }
}
