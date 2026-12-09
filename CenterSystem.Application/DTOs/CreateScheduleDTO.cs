using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class CreateScheduleDTO
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public DayOfWeek Day { get; set; }
        public TimeSpan Time { get; set; } = TimeSpan.FromDays(1);
    }
}
