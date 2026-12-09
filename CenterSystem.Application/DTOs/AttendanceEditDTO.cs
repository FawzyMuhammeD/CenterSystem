namespace CenterSystem.Application.DTOs
{
    public class AttendanceEditDTO
    {
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public int GroupId { get; set; }

        public DateTime Date { get; set; }

        public bool IsPresent { get; set; }
    }
}
