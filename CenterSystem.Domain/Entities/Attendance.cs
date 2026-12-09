using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Attendance : BaseEntity
    {
        public int StudentId { get; set; }
        public int GroupId { get; set; }

        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }

        // Relationships
        public virtual Student? Student { get; set; }
        public virtual Group? Group { get; set; }
    }
}
