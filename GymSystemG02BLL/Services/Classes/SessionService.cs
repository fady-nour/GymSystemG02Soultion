using AutoMapper;
using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels.SessionViewModel;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitWork _unitWork;
        private readonly IMapper mapper;

        public SessionService(IUnitWork unitWork, IMapper mapper)
        {
            _unitWork = unitWork;
            this.mapper = mapper;
        }

        public bool CreateSession(CreateSessionViewModel createSession)
        {
            try
            {
                if (!IsTrainerExist(createSession.TrainerId)) return false;
                if (!IsCategoryExist(createSession.CategoryId)) return false;
                if (!IsDateTimeVAlid(createSession.StartDate, createSession.EndDate)) return false;
                if (createSession.Capacity > 25 || createSession.Capacity < 0) return false;
                var SessionEntity = mapper.Map<Session>(createSession);
                _unitWork.GetRepository<Session>().Add(SessionEntity);
                return _unitWork.saveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;

            }
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var sessions = _unitWork.SessionRepository.GetAllSessionWithTrainerAndCategory();
            if (!sessions.Any()) return [];
            return sessions.Select(s => new SessionViewModel
            {
                Id = s.Id,
                Description = s.Description,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                TrainerName = s.SessionTrainer.Name,
                Capacity = s.Capacity,
                AvaliableSlot = s.Capacity - _unitWork.SessionRepository.GetCountOfBokedSlots(s.Id),
                CategoryName = s.SessionCategory.CategoryName,


            });

        }

        public SessionViewModel GetSessionById(int id)
        {
            var session = _unitWork.SessionRepository.GetSessionWithTrainerAndCategory(id);
            if (session == null) return null;
            //return new SessionViewModel
            //{
            //    Id = id,
            //    Description = session.Description,
            //    StartDate = session.StartDate,
            //    EndDate = session.EndDate,
            //    Capacity = session.Capacity,
            //    TrainerName= session.SessionTrainer.Name,
            //    CategoryName = session.SessionCategory.CategoryName,
            //    AvaliableSlot=session.Capacity - _unitWork.SessionRepository.GetCountOfBokedSlots(session.Id)



            //};

            //allow automapper

            var MappedSession = mapper.Map<Session, SessionViewModel>(session);
            MappedSession.AvaliableSlot = MappedSession.Capacity - _unitWork.SessionRepository.GetCountOfBokedSlots(MappedSession.Id);
            return MappedSession;

        }
        public bool UpdateSession(UpdateSessionViewModel updateSession, int Id)
        {
            try
            {
                var session = _unitWork.SessionRepository.GetById(Id);
                if (!IsSessionAvaliableForUpdate(session!)) return false;
                if (!IsTrainerExist(updateSession.TrainerId)) return false;
                if (!IsDateTimeVAlid(updateSession.StartDate, updateSession.EndDate)) return false;

                mapper.Map(updateSession, session);
                session!.UpdatedAt = DateTime.Now;
                _unitWork.SessionRepository.update(session);
                return _unitWork.saveChanges() > 0;


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public UpdateSessionViewModel? GetSessionToUpdate(int SessionId)
        {
            var session = _unitWork.GetRepository<Session>().GetById(SessionId);
            if (!IsSessionAvaliableForUpdate(session)) return null;
            return mapper.Map<UpdateSessionViewModel>(session);
        }
        public bool RemoveSession(int SessionId)
        {
            try
            {
                var session = _unitWork.SessionRepository.GetById(SessionId);
                if (!IsSessionAvaliableForDelete(session!)) return false;

                _unitWork.SessionRepository.Delete(session);
                return _unitWork.saveChanges() > 0;


            }
            catch (Exception)
            {
                {
                    return false;
                }
            }

        }
        public IEnumerable<TrainerSelectViewModel> GetTrainerForSession()
        {
            var trainers = _unitWork.GetRepository<Trainer>().GetAll();
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public IEnumerable<CategorySelectViewModel> GetCategoryForSession()
        {
            var trainers = _unitWork.GetRepository<Category>().GetAll();
            return mapper.Map<IEnumerable<CategorySelectViewModel>>(trainers);
        }

        #region HelpeMethod

        private bool IsTrainerExist(int TrainerId)
        {
            return _unitWork.GetRepository<Trainer>().GetById(TrainerId) != null;

        }
        private bool IsCategoryExist(int CategoryId)
        {
            return _unitWork.GetRepository<Category>().GetById(CategoryId) != null;

        }
        private bool IsDateTimeVAlid(DateTime StartDateTime, DateTime EndDate)
        {
            return StartDateTime < EndDate;

        }

      
        private bool IsSessionAvaliableForUpdate(Session session)
        {
            if (session == null) return false;
            if (session.EndDate < DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now) return false;
            var ActiveBooking = _unitWork.SessionRepository.GetCountOfBokedSlots(session.Id) > 0;
            if (ActiveBooking) return false;
            return true;
        }
        private bool IsSessionAvaliableForDelete(Session session)
        {
            if (session == null) return false;
            //if (session.EndDate < DateTime.Now) return false;
            if (session.StartDate > DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;
            var ActiveBooking = _unitWork.SessionRepository.GetCountOfBokedSlots(session.Id) > 0;
            if (ActiveBooking) return false;
            return true;
        }

       

        #endregion


    }
}