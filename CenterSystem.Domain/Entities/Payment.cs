using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int StudentId { get; set; }
        public int GroupId { get; set; }
        public int? InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        

        public virtual Invoice? Invoice { get; set; }
        public virtual Student? Student { get; set; }
        public virtual Group? Group { get; set; }
    }
}
