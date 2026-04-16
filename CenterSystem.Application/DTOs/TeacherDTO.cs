using CenterSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class TeacherDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Phone { get; set; }

        public int SubjectId { get; set; }
        public string SubjectName { get; set; }

        public decimal ProfitPercentage { get; set; }

        public int GroupsCount { get; set; }
    }
}
