using GymSystemG02DAL.Data.Contexts;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymuUserDbcontext _dbcontext;

        public PlanRepository(GymuUserDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public IEnumerable<Plan> GetAll()
        {
            return _dbcontext.Plans.ToList();
        }

        public Plan GetPlanById(int MemberId)
        {
           return _dbcontext.Plans.Find(MemberId);
        }

        public int Update(Plan plan)
        {
            _dbcontext.Plans.Update(plan);
            return _dbcontext.SaveChanges();
           
        }
    }
}
