using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CenterSystem.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<PaymentDTO>> GetAllAsync()
        {
            return await _unitOfWork.Payments
                .GetQueryable()
                .Select(p => new PaymentDTO
                {
                    StudentId = p.StudentId,
                    StudentName = p.Student != null ? p.Student.Name : string.Empty,
                    GroupId = p.GroupId,
                    GroupName = p.Group != null ? p.Group.Name : string.Empty,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                })
                .ToListAsync();
        }

        public async Task AddPaymentAsync(CreatePaymentDTO dto)
        {
            var payment = new Payment
            {
                StudentId = dto.StudentId,
                GroupId = dto.GroupId,
                InvoiceId = dto.InvoiceId,
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
            };

                 await _unitOfWork.Payments.AddAsync(payment);

            if (dto.InvoiceId > 0)
            {
                var totalPaidBefore = await _unitOfWork.Payments
                    .GetQueryable()
                    .Where(p => p.InvoiceId == dto.InvoiceId)
                    .SumAsync(p => p.Amount);

                var invoice = await _unitOfWork.Invoices
                    .GetByIdAsync(dto.InvoiceId);

                if (invoice != null && 
                    !invoice.IsPaid &&
                    totalPaidBefore + dto.Amount >= invoice.TotalAmount)
                {
                    invoice.IsPaid = true;
                  await  _unitOfWork.Invoices.AddAsync(invoice);
                }
            }
            await _unitOfWork.CompleteAsync();

        }

        public async Task<List<PaymentDTO>> GetStudentPaymentsAsync(int studentId)
        {
            return await _unitOfWork.Payments
                .GetQueryable()
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.PaymentDate)
                .Select(p => new PaymentDTO
                {
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                })
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPaidAsync(int studentid, int groupid)
        {
            return await _unitOfWork.Payments
                .GetQueryable()
                .Where(p => p.StudentId == studentid && p.GroupId == groupid)
                .Select(p => p.Amount)
                .DefaultIfEmpty(0)
                .SumAsync();
        }

    }
}
