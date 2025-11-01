using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Entities
{
    public class Member : GymUser
    {
        //because exit created at in base entity  and member inherit from gym user
        //and gym user inherit from nase entity in confiqure change collumname into ioin data
        public string Photo { get; set; } = null!;
        #region 1:1 relationship
       public HealthRecord HealthRecord { get; set; }



        #endregion
        #region M:M MemberPlan

        public ICollection<Membership> Memberships { get; set; }
        #endregion
        #region M:M MemberSession

        public ICollection<MemberSession> MemberSessions { get; set; }
        #endregion
    }
}
