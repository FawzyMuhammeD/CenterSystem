using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Schedule : BaseEntity
    {

        public int GroupId { get; set; }
        public string GroupeName { get; set; } = string.Empty;
        public DayOfWeek Day { get; set; }
        public TimeSpan Time { get; set; } 

        // Relationships
        public virtual Group? Group { get; set; }

    }
}
