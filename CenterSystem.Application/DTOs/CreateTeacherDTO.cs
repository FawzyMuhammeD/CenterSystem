using CenterSystem.Domain.Entities;

namespace CenterSystem.Application.DTOs
{
    public class CreateTeacherDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int SubjectId { get; set; }
        public decimal ProfitPercentage { get; set; }
        public int GroupsCount { get; set; }

    }
}
