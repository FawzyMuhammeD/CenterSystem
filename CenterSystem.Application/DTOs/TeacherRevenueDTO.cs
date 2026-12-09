namespace CenterSystem.Application.DTOs
{
    public class TeacherRevenueDTO
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;

        public decimal TotalRevenue { get; set; }
        //public decimal TeacherProfit { get; set; }

        public int StudentsCount { get; set; }
        public int GroupsCount { get; set; }
    }
}   
