namespace CenterSystem.Application.DTOs
{
    public class DashboardDTO
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRemaining { get; set; }
        public int StudentsCount { get; set; }
        public int TeacherCount { get; set; }
        public int InvoicesCount { get; set; }
        public required List<ChartItemDTO> Chart { get; set; }
        public required List<ChartItemDTO> RevenueChart { get; set; }
        public required List<ChartItemDTO> AttendanceChart { get; set; }
    }

    public class ChartItemDTO
    {
        public string? Date { get; set; }
        public decimal Amount { get; set; }
        public string? Label { get; set; }
        public decimal Value { get; set; }
    }
}
