using CenterSystem.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CenterSystem.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<IEnumerable<InvoiceDTO>> GetAllAsync();
        Task<InvoiceDTO> GetByIdAsync(int id);
        Task<PagedResult<InvoiceDTO>> GetPagedAsync(string search, int pageNumber, int pageSize);
       // Task<List<StudentBillingDTO>> CalculateFees(int groupId, DateTime from, DateTime to);
        Task AddAsync(InvoiceDTO dto);
        Task UpdateAsync(InvoiceDTO dto);
        Task DeleteAsync(int id);
    }
}
