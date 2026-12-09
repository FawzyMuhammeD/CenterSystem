using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CenterSystem.Application.Services
{
    public class BillingService : IBillingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BillingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<StudentBillingDTO>> CalculateFees(int groupId, DateTime from, DateTime to)
        {
            var group = await _unitOfWork.Groups
                .GetByIdAsync(groupId);

            if (group is null)
                throw new ArgumentException("Group not found");

            var data = await _unitOfWork.Attendances
                .GetQueryable()
                .Where(a =>
                a.GroupId == groupId &&
                a.Date >= from &&
                a.Date <= to)
                .GroupBy(a => new { a.StudentId, Name = a.Student != null ? a.Student.Name : string.Empty })  
                .Select(g => new
                {
                    StudentName = g.Key.Name,
                    Total = g.Count(),
                    Present = g.Count(x => x.IsPresent)
                })
                .ToListAsync();

            var result = new List<StudentBillingDTO>();

            foreach (var item in data)
            {
                decimal totalAmount = 0;

                switch (group.BillingType)
                {
                    case BillingType.PerSession:
                        totalAmount = item.Present * group.PricePerSession;
                        break;

                    case BillingType.Monthly:
                        totalAmount = group.MonthlyFee ?? 0;
                        break;

                    case BillingType.Hybrid:
                        var baseFee = group.MonthlyFee ?? 0;
                        var extra = item.Present * group.PricePerSession;
                        totalAmount = baseFee + extra;
                        break;
                }

                result.Add(new StudentBillingDTO
                {
                    StudentName = item.StudentName,
                    TotalSessions = item.Total,
                    AttendedSessions = item.Present,
                    PricePerSession = group.PricePerSession,
                    TotalAmount = totalAmount
                });
            }

            return result;
        }
    }
}
