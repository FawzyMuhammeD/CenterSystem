using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Student : BaseEntity
    {
        
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string ParentPhone { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public virtual ICollection<StudentGroup> StudentGroups { get; set; } = new List<StudentGroup>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
