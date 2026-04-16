using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Student : BaseEntity
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string ParentPhone { get; set; }
        public string Grade { get; set; }
      

        // Relationships
        public virtual ICollection<StudentGroup> StudentGroups { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
    }
}
