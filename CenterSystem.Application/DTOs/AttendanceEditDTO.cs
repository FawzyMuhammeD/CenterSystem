using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class AttendanceEditDTO
    {
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public int GroupId { get; set; }

        public DateTime Date { get; set; }

        public bool IsPresent { get; set; }
    }
}
