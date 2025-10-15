using GymSystemG02DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {

        Plan GetPlanById(int id);

        int Update(Plan plan);
        IEnumerable<Plan> GetAll();


    }
}
