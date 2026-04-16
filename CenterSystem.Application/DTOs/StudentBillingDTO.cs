using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class StudentBillingDTO
    {
        public string StudentName { get; set; }

        public int TotalSessions { get; set; }
        public int AttendedSessions { get; set; }

        public decimal PricePerSession { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
