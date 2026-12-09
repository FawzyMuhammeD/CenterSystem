using CenterSystem.Application.DTOs;

namespace CenterSystem.Application.Interfaces
{
    public interface IBillingService
    {
        Task<List<StudentBillingDTO>> CalculateFees(int groupId, DateTime from, DateTime to);
    }
}
