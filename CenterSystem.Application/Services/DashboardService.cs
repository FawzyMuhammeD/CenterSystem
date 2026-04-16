using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            var invoices = await _unitOfWork.Invoices.GetAllAsync();
            var payments = await _unitOfWork.Payments.GetAllAsync();
            var students = await _unitOfWork.Students.GetAllAsync();
            var attendance = await _unitOfWork.Attendances.GetAllAsync();

            var total = invoices.Sum(i => i.TotalAmount);
            var paid = payments.Sum(p => p.Amount);

            // 📊 Revenue per day
            var revenueChart = invoices
                .GroupBy(i => i.CreatedAt.Date)
                .Select(g => new ChartItemDTO
                {
                    Label = g.Key.ToString("MM-dd"),
                    Value = g.Sum(x => x.TotalAmount)
                }).ToList();

            // 📊 Attendance per day
            var attendanceChart = attendance
                .GroupBy(a => a.Date.Date)
                .Select(g => new ChartItemDTO
                {
                    Label = g.Key.ToString("MM-dd"),
                    Value = g.Count(x => x.IsPresent)
                }).ToList();

            return new DashboardDTO
            {
                TotalRevenue = total,
                TotalPaid = paid,
                TotalRemaining = total - paid,

                StudentsCount = students.Count(),
                InvoicesCount = invoices.Count(),

                RevenueChart = revenueChart,
                AttendanceChart = attendanceChart
            };
        }
    }
}
