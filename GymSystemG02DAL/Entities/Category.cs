using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Entities
{
    internal class Category:BaseEntity
    {
        public string CategoryName { get; set; } = null!;
        #region 1:m session

        public ICollection<Session> Sessions { get; set; }
        #endregion
    }
}
