using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Teacher : BaseEntity
    {
        public string Name { get; set; }
        public string Phone { get; set; }

        public int SubjectId { get; set; }
        public decimal ProfitPercentage { get; set; }

        // Relationships
        public virtual Subject Subject { get; set; }
        public virtual ICollection<Group> Groups { get; set; }
    }
}
