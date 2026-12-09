using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Enums
{
    public enum BillingType
    {
        [Display(Name = "حسب الحصة")]
        PerSession = 1,

        [Display(Name = "اشتراك شهري")]
        Monthly = 2,

        [Display(Name = "اشتراك زيادة لو زود حصص")]
        Hybrid = 3
    }
}
