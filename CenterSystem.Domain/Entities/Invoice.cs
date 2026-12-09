using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Invoice : BaseEntity
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int GroupId { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public decimal TotalAmount { get; set; }

        public bool IsPaid { get; set; }

        // Navigation
        public virtual Student? Student { get; set; } 
        public virtual Group? Group { get; set; }

        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<InvoiceItem> Items { get; set; }  = new List<InvoiceItem>();
    }
}
