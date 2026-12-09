namespace CenterSystem.Application.DTOs
{
    public class StudentBillingDTO
    {
        public string? StudentName { get; set; }

        public int TotalSessions { get; set; }
        public int AttendedSessions { get; set; }

        public decimal PricePerSession { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
