using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class DashboardDTO
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRemaining { get; set; }

        public int StudentsCount { get; set; }
        public int InvoicesCount { get; set; }

        public List<ChartItemDTO> Chart { get; set; }
        public List<ChartItemDTO> RevenueChart { get; set; }
        public List<ChartItemDTO> AttendanceChart { get; set; }
    }

    public class ChartItemDTO
    {
        public string Date { get; set; }
        public decimal Amount { get; set; }
        public string Label { get; set; }
        public decimal Value { get; set; }
    }
}
