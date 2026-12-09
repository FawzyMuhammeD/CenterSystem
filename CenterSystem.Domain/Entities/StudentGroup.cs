using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class StudentGroup : BaseEntity
    {
        public int StudentId { get; set; }
        public int GroupId { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.Now;

        // Relationships
        public virtual Student? Student { get; set; }
        public virtual Group? Group { get; set; }
        public virtual required ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
    
    }

