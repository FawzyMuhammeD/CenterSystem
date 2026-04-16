using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using CenterSystem.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Student> Students { get; }
        public IGenericRepository<Teacher> Teachers { get; }
        public IGenericRepository<Attendance> Attendances { get; }
        public IGenericRepository<Group> Groups { get; }
        public IGenericRepository<Payment> Payments { get; }
        public IGenericRepository<Invoice> Invoices { get; }
        public IGenericRepository<InvoiceItem> InvoiceItems { get; }
        public IGenericRepository<Subject> Subjects { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Students = new GenericRepository<Student>(_context);
            Teachers = new GenericRepository<Teacher>(_context);
            Attendances = new GenericRepository<Attendance>(_context);
            Groups = new GenericRepository<Group>(_context);
            Payments = new GenericRepository<Payment>(_context);
            Invoices = new GenericRepository<Invoice>(_context);
            InvoiceItems = new GenericRepository<InvoiceItem>(_context);
            Subjects = new GenericRepository<Subject>(_context);
        }

        public async Task<int> CompleteAsync()
            => await _context.SaveChangesAsync();

        public void Dispose()
            => _context.Dispose();
    }
}
