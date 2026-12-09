using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class CreatePaymentDTO
    {
        public int StudentId { get; set; }
        public int GroupId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
    }
}
