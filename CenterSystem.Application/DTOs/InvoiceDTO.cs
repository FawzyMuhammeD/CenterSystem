namespace CenterSystem.Application.DTOs
{
    public class InvoiceDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        
        public DateTime CreatedAt { get; set; }
    }
}
