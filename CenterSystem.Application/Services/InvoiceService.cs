using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CenterSystem.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<InvoiceDTO> GenerateAsync(int studentId, int groupId, DateTime from, DateTime to)
        {
            var attendances = await _unitOfWork.Attendances
                .GetQueryable()
                .Where(a => a.StudentId == studentId &&
                            a.GroupId == groupId &&
                            a.Date >= from &&
                            a.Date <= to &&
                            a.IsPresent)
                .ToListAsync();

            var group = await _unitOfWork.Groups.GetByIdAsync(groupId);
            var student = await _unitOfWork.Students.GetByIdAsync(studentId);

            var totalSessions = attendances.Count;
            var totalAmount = totalSessions * group.PricePerSession;

            var invoice = new Invoice
            {
                StudentId = studentId,
                GroupId = groupId,
                FromDate = from,
                ToDate = to,
                TotalAmount = totalAmount,
                IsPaid = false
            };

            await _unitOfWork.Invoices.AddAsync(invoice);
            await _unitOfWork.CompleteAsync();

            var item = new InvoiceItem
            {
                InvoiceId = invoice.Id,
                Description = $"عدد {totalSessions} حصة",
                Amount = totalAmount
            };

            await _unitOfWork.InvoiceItems.AddAsync(item);
            await _unitOfWork.CompleteAsync();

            return new InvoiceDTO
            {
                InvoiceId = invoice.Id,
                StudentName = student.Name,
                From = from,
                To = to,
                Total = totalAmount,
                Paid = 0,
                Items = new List<InvoiceItemDTO>
            {
                new InvoiceItemDTO
                {
                    Decription = item.Description,
                    Amount = item.Amount
                }
            }
            };
        }

        public async Task AddPaymentAsync(PaymentDTO dto)
        {
            var payment = new Payment
            {
                InvoiceId = dto.InvoiceId,
                Amount = dto.Amount,
                PaymentDate = DateTime.Now
            };

            await _unitOfWork.Payments.AddAsync(payment);

            var invoice = await _unitOfWork.Invoices.GetByIdAsync(dto.InvoiceId);

            var paid = _unitOfWork.Payments
                .GetQueryable()
                .Where(p => p.InvoiceId == dto.InvoiceId)
                .Sum(p => p.Amount);

            if (paid >= invoice.TotalAmount)
                invoice.IsPaid = true;

            await _unitOfWork.CompleteAsync();
        }

        public async Task<List<InvoiceDTO>> GetAllAsync()
        {
            var data = await _unitOfWork.Invoices
                .GetQueryable()
                .Select(i => new InvoiceDTO
                {
                    InvoiceId = i.Id,
                    StudentName = i.Student.Name,
                    Total = i.TotalAmount,
                    Paid = i.Payments.Sum(p => p.Amount)
                })
                .ToListAsync();

            return data;
        }
    }
}

