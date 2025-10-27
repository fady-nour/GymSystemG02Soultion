using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Classes
{
    public class AnalysticsService : IAnalysticsService
    {
        private readonly IUnitWork _unitWork;

        public AnalysticsService(IUnitWork unitWork)
        {
            _unitWork = unitWork;
        }
        public AnalysticsViewModel GetAnalysticsData()
        {
            return new AnalysticsViewModel
            {
                ActiveMembers = _unitWork.GetRepository<Membership>().GetAll().Count(m => m.Status == "Active"),
                TotalMembers = _unitWork.GetRepository<Member>().GetAll().Count(),
                TotalTrainers = _unitWork.GetRepository<Trainer>().GetAll().Count(),
                UpcomingSessions = _unitWork.SessionRepository.GetAll().Count(p => p.StartDate >= DateTime.Now),
                OngoingSessions = _unitWork.SessionRepository.GetAll().Count(p => p.StartDate >= DateTime.Now && p.EndDate <= DateTime.Now),
                CompletedSessions = _unitWork.SessionRepository.GetAll().Count(p => p.EndDate <= DateTime.Now),
            };

          
        }
    }
}
