using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class PaymentDTO
    {
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }

    }
}
