using CenterSystem.Domain.Entities;

namespace CenterSystem.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Student> Students { get; }
        IGenericRepository<Teacher> Teachers { get; }
        IGenericRepository<Attendance> Attendances { get; }
        IGenericRepository<Group> Groups { get; }
        IGenericRepository<StudentGroup> StudentGroups { get; }
        IGenericRepository<Payment> Payments { get; }
        IGenericRepository<Invoice> Invoices { get; }
        IGenericRepository<InvoiceItem> InvoiceItems { get; }
        IGenericRepository<Subject> Subjects { get; }
        IGenericRepository<Schedule> Schedules { get; } 

        Task<int> CompleteAsync();
    }
}
