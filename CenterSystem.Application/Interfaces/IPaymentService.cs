using CenterSystem.Application.DTOs;

namespace CenterSystem.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<List<PaymentDTO>> GetAllAsync();
        Task AddPaymentAsync(CreatePaymentDTO dto);
        Task<List<PaymentDTO>> GetStudentPaymentsAsync(int studentId);
        Task<decimal> GetTotalPaidAsync(int studentid , int groupid);

    }
}
