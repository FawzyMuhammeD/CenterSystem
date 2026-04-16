using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class TeacherRevenueDTO
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }

        public decimal TotalRevenue { get; set; }
        public decimal TeacherProfit { get; set; }

        public int StudentsCount { get; set; }
        public int GroupsCount { get; set; }
    }
}
