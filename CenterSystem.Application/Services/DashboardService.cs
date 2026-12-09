using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CenterSystem.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardDTO> GetDataAsync()
        {
            var total = await _unitOfWork.Invoices
                .GetQueryable()
                .AsNoTracking()
                .SumAsync(i => (decimal?)i.TotalAmount) ?? 0;
            var paid = await _unitOfWork.Payments
                .GetQueryable()
                .AsNoTracking()
                .SumAsync(p => (decimal?)p.Amount) ?? 0;
            var studentsCount = await _unitOfWork.Students
                .GetQueryable()
                .AsNoTracking()
                .CountAsync();
            var invoicesCount = await _unitOfWork.Invoices
                .GetQueryable()
                .AsNoTracking()
                .CountAsync();
            var teachercount = await _unitOfWork.Teachers
                .GetQueryable()
                .AsNoTracking()
                .CountAsync();

            
            var revenueData = await _unitOfWork.Invoices.GetQueryable()
                .GroupBy(i => i.CreatedAt.Date)
                .AsNoTracking()
                .Select(g => new
                {
                    Date = g.Key,
                    Value = g.Sum(x => x.TotalAmount)
                })
                .ToListAsync();

            var revenueChart = revenueData
                .Select(x => new ChartItemDTO
                {
                    Label = x.Date.ToString("MM-dd"),
                    Value = x.Value
                }).ToList();

            var attendanceData = await _unitOfWork.Attendances.
                 GetQueryable()
                .GroupBy(a => a.Date.Date)
                .AsNoTracking()
                .Select(g => new
                {
                    Date = g.Key,
                    Value = g.Count(x => x.IsPresent)
                })
                .ToListAsync();

            var attendanceChart = attendanceData
                .Select(x => new ChartItemDTO
                {
                    Label = x.Date.ToString("MM-dd"),
                    Value = x.Value
                }).ToList();

            return new DashboardDTO
            {
                TotalRevenue = total,
                TotalPaid = paid,
                TotalRemaining = total - paid,
                StudentsCount = studentsCount,
                TeacherCount = teachercount,
                InvoicesCount = invoicesCount,
                Chart = new List<ChartItemDTO>(), 
                RevenueChart = revenueChart,
                AttendanceChart = attendanceChart
            };
        }
    }
}
