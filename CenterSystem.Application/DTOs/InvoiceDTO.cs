using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.DTOs
{
    public class InvoiceDTO
    {
        public int InvoiceId { get; set; }

        public string StudentName { get; set; }

        public DateTime From { get; set; }
        public DateTime To { get; set; }

        public decimal Total { get; set; }

        public decimal Paid { get; set; }
        public decimal Remaining => Total - Paid;

        public List<InvoiceItemDTO> Items { get; set; } = new();
    }
}
