using CenterSystem.Domain.Enums;

namespace CenterSystem.Domain.Entities
{
    public class Group : BaseEntity
    {
        public string Name { get; set; }

        public int TeacherId { get; set; }
        public int SubjectId { get; set; }

        public decimal Price { get; set; }
        public int MaxStudents { get; set; }
        public decimal PricePerSession { get; set; }
        public decimal? MonthlyFee { get; set; }
        public BillingType BillingType { get; set; }

        // Relationships
        public virtual Teacher Teacher { get; set; }
        public virtual Subject Subject { get; set; }

        public virtual ICollection<StudentGroup> StudentGroups { get; set; }
        public virtual ICollection<Schedule> Schedules { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
    }
}
