using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Entities
{
    internal class Membership:BaseEntity
    {
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public Member Member { get; set; }
        public DateTime EndDate { get; set; }
        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now)
                    return "Expired";
                else
                    return "Active";
            }
        }
    }
}
