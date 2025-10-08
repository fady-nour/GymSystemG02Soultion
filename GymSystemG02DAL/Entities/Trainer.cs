using GymSystemG02DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Entities
{
    internal class Trainer:GymUser
    {
        //confiqure hiredate
        public Specialites Specialites { get; set; }
        #region 1:M SessionTrainer
      
        public ICollection<Session> TrainerSessions { get; set; }

        #endregion
    }
}
