using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Entities
{
    internal class HealthRecord :BaseEntity
    {
        public decimal Hight { get; set; }
        public decimal Weight { get; set; }
        public string BloodType { get; set; }
        public string? Note { get; set; }
        //Last uupdate use colum where exist entity updated add entity

    }
}
