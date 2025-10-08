using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Entities
{
    internal class Plan:BaseEntity
    {
        public string? Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        #region M:M MemberPlan

        public ICollection<Membership> Plans { get; set; }
        #endregion

    }
}
