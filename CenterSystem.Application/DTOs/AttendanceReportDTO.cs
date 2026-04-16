using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class AttendanceReportDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays => TotalDays - PresentDays;

        public double AttendancePercentage =>
            TotalDays == 0 ? 0 : (double)PresentDays / TotalDays * 100;
    }
}
