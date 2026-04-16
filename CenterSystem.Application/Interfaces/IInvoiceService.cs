using CenterSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<InvoiceDTO> GenerateAsync(int studentId, int groupId, DateTime from, DateTime to);

        Task AddPaymentAsync(PaymentDTO dto);

        Task<List<InvoiceDTO>> GetAllAsync();
    }
}
