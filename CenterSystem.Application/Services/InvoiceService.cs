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


        public async Task<IEnumerable<InvoiceDTO>> GetAllAsync()
        {
            return await _unitOfWork.Invoices
                .GetQueryable()
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new InvoiceDTO
                {
                    Id = i.Id,
                    StudentId = i.StudentId,
                    StudentName = i.StudentName,
                    GroupId = i.GroupId,
                    GroupName = i.Group.Name,
                    FromDate = i.FromDate,
                    ToDate = i.ToDate,
                    TotalAmount = i.TotalAmount,
                    IsPaid = i.IsPaid,
                    CreatedAt = i.CreatedAt
                }).ToListAsync();
        }

        public async Task<InvoiceDTO> GetByIdAsync(int id)
        {

            var invoice = await _unitOfWork.Invoices
                .GetByIdAsync(id);

            if (invoice is null)
                throw new ArgumentNullException("No Invoice Found");

            return new InvoiceDTO
            {
                Id = invoice.Id,
                StudentId = invoice.StudentId,
                StudentName = invoice.Student.Name,
                GroupId = invoice.GroupId,
                GroupName = invoice.Group.Name,
                FromDate = invoice.FromDate,
                ToDate = invoice.ToDate,
                TotalAmount = invoice.TotalAmount,
                IsPaid = invoice.IsPaid,
                CreatedAt = invoice.CreatedAt
            };

        }

        public async Task AddAsync(InvoiceDTO dto)
        {
            var invoice = new Invoice
            {
                StudentId = dto.StudentId,
                StudentName = dto.StudentName = string.Empty,
                GroupId = dto.GroupId,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                TotalAmount = dto.TotalAmount,
                IsPaid = dto.IsPaid,
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.Invoices.AddAsync(invoice);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateAsync(InvoiceDTO dto)
        {
            var invoice = await _unitOfWork.Invoices
                .GetByIdAsync(dto.Id);

            if (invoice is null)
                throw new ArgumentNullException("No Invoice Found");

            invoice.StudentId = dto.StudentId;
            invoice.GroupId = dto.GroupId;
            invoice.FromDate = dto.FromDate;
            invoice.ToDate = dto.ToDate;
            invoice.TotalAmount = dto.TotalAmount;
            invoice.IsPaid = dto.IsPaid;

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices
                .GetByIdAsync(id);

            if (invoice != null)
            
                _unitOfWork.Invoices.Delete(invoice);
                await _unitOfWork.CompleteAsync();
            
        }
















        public async Task<PagedResult<InvoiceDTO>> GetPagedAsync(string search, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.Invoices
                .GetQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(i=>
                i.Student.Name.Contains(search) ||
                i.Group.Name.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .AsNoTracking()
                .OrderByDescending(i => i.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InvoiceDTO
                {
                    Id = i.Id,
                    StudentId = i.StudentId,
                    StudentName = i.Student.Name,
                    GroupId = i.GroupId,
                    GroupName = i.Group.Name,
                    FromDate = i.FromDate,
                    ToDate = i.ToDate,
                    TotalAmount = i.TotalAmount,
                    IsPaid = i.IsPaid,
                    CreatedAt = i.CreatedAt

                }).ToListAsync();

            return new PagedResult<InvoiceDTO> 
            { Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        private InvoiceDTO MapToDTO(Invoice invoice)
        {
            return new InvoiceDTO
            {
                Id = invoice.Id,
                StudentId = invoice.StudentId,
                StudentName = invoice.StudentName,
                GroupId = invoice.GroupId,
                GroupName = invoice.Group.Name,
                FromDate = invoice.FromDate,
                ToDate = invoice.ToDate,
                TotalAmount = invoice.TotalAmount,
                IsPaid = invoice.IsPaid,
                CreatedAt = invoice.CreatedAt
            };
        }


    }
}
