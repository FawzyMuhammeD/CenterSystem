namespace CenterSystem.Application.DTOs
{
    public class AttendanceByGroupDTO
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }

        public int GroupId { get; set; }

        public bool IsPresent { get; set; }
    }
}
