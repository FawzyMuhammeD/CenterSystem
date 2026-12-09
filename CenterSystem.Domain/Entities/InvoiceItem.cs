using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class InvoiceItem : BaseEntity
    {
        public int InvoiceId { get; set; }

        public string? Description { get; set; }
        public decimal Amount { get; set; }

        public virtual Invoice? Invoice { get; set; }
    }
}
