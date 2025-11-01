using GymSystemG02DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Repositories.Interfaces
{
    public interface ISessionRepository :IGenericRepository<Session>
    {

        IEnumerable<Session> GetAllSessionWithTrainerAndCategory();
        int GetCountOfBokedSlots(int Id);
        Session GetSessionWithTrainerAndCategory(int Id);
    }
}
