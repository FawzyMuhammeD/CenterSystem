using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CenterSystem.Domain.Entities
{
    public class Subject : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public virtual  ICollection<Teacher> Teachers { get; set; }
            = new List<Teacher>();
        public virtual  ICollection<Group> Groups { get; set; }
            = new List<Group>();    
    }
}
