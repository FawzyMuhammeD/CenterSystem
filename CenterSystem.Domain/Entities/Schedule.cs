using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Schedule :BaseEntity
    {
        public int GroupId { get; set; }

        public DayOfWeek Day { get; set; }
        public TimeSpan Time { get; set; }

        // Relationships
        public virtual Group Group { get; set; }

    }
}
