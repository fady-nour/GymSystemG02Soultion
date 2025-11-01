using GymSystemG02DAL.Data.Contexts;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymuUserDbcontext _dbcontext;

        public SessionRepository(GymuUserDbcontext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public IEnumerable<Session> GetAllSessionWithTrainerAndCategory()
        {
            return _dbcontext.Sessions.Include(x => x.SessionTrainer)
                 .Include(p => p.SessionCategory).ToList();

        }

        public int GetCountOfBokedSlots(int Id)
        {
            return _dbcontext.MemberSessions.Count(p => p.SessionId == Id); }

        public Session GetSessionWithTrainerAndCategory(int Id)
        {
            return _dbcontext.Sessions.Include(x => x.SessionTrainer)
                .Include(x => x.SessionCategory)
                .FirstOrDefault(x=>x.Id==Id);
           
        }
    } 
}
