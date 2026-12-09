using CenterSystem.Application.DTOs;

namespace CenterSystem.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDTO> GetDataAsync();
    }
}
