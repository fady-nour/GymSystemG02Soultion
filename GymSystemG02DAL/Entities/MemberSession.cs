using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Entities
{
    internal class MemberSession:BaseEntity
    {
        public int MemberId { get; set; }
        public int SessionId { get; set; }
        public Member Member { get; set; }
        public Session Session { get; set; }
        public bool IsAttened { get; set; }
    }
}
