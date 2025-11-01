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
    public class TrainerService : ITrainerService
    {
        private readonly IUnitWork _unitWork;
    

        public TrainerService(IUnitWork unitWork)
        {
            _unitWork = unitWork;
        }
        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            #region Firstway
            // var trainers = _tainerRepository.GetAll() ?? [];
            // if (trainers is null) return null;
            // var Trainrs = new List<TrainerViewModel>();
            // foreach (var trainer in trainers)
            // {
            //     var trainermodelview = new TrainerViewModel()
            //     {
            //         Name = trainer.Name,
            //         Email = trainer.Email,
            //         Phone = trainer.Phone,
            //         Specialites = trainer.Specialites,


            //     };
            //     Trainrs.Add(trainermodelview);
            //}
            // return Trainrs;
            #endregion
            #region Second way
            var trainers = _unitWork.GetRepository<Trainer>().GetAll() ?? [];
            if (trainers is null) return null;
            var trainerviewmodels = trainers.Select(x => new TrainerViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Specialites = x.Specialites.ToString(),
            });
            return trainerviewmodels;

            #endregion
        }



        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
        
                if (ISExistEmail(createdTrainer.Email) || ISExistPhone(createdTrainer.Phone)) return false;
                var trainer = new Trainer()
                {
                    Name = createdTrainer.Name,
                    Email = createdTrainer.Email,
                    Phone = createdTrainer.Phone,
                    Specialites = createdTrainer.Specialites,
                    DateOfBirth = createdTrainer.DateOfBirth,
                    Gender = createdTrainer.Gender,
                    Address = new Address()
                    {
                        BuildingNumber = createdTrainer.BuildingNumbers,
                        Street = createdTrainer.Street,
                        City = createdTrainer.City,

                    }


                };
                _unitWork.GetRepository<Trainer>().Add(trainer);
                return _unitWork.saveChanges() > 0;
            }
            catch (Exception ex)
            {

                return false;
            }



        }

        public TrainerViewModel GetTrainerDetails(int Id)
        {
            var trainer = _unitWork.GetRepository<Trainer>().GetById(Id);
            if (trainer == null) return null;
            var trainerviewmodel = new TrainerViewModel()
            {
                
                Name = trainer.Name,
                Specialites = trainer.Specialites.ToString(),
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth,
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
            };
            return trainerviewmodel;



        }

        public TrainerToUpdateViewModel GetTrainerToUpdate(int TrainerId)
        {
            var trainer = _unitWork.GetRepository<Trainer>().GetById(TrainerId);
            var trainertoupdatamodel = new TrainerToUpdateViewModel()
            {
                BuildingNumbers = trainer.Address.BuildingNumber,
                City = trainer.Address.City,
                Street = trainer.Address.Street,
                Email = trainer.Email,
                Name = trainer.Name,
                Phone = trainer.Phone,

            };
            return trainertoupdatamodel;

        }

        public bool UpdateTrainer(int TrainerId, TrainerToUpdateViewModel updatTrainer)
        {
            if (ISExistEmail(updatTrainer.Email) || ISExistPhone(updatTrainer.Phone)) return false;
            var trainer = _unitWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer is null) return false;
            trainer.Email = updatTrainer.Email;
            trainer.Phone = updatTrainer.Phone;
            trainer.Address.BuildingNumber = updatTrainer.BuildingNumbers;
            trainer.Address.Street = updatTrainer.Street;
            trainer.Address.City = updatTrainer.City;
            trainer.Specialites = updatTrainer.Specialites;
            _unitWork.GetRepository<Trainer>().update(trainer);
            return _unitWork.saveChanges() > 0;


        }

        public bool DeleteTrainer(int TrainerId)
        {
            var trainer = _unitWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer is null) return false;
            var HasFutureSession = _unitWork.GetRepository<MemberSession>().GetAll(p => p.Id == TrainerId && p.Session.StartDate > DateTime.Now).Any();
            if (HasFutureSession) return false;
            _unitWork.GetRepository<Trainer>().Delete(trainer);
            return _unitWork.saveChanges() > 0;

        }



        #region HelperMethod
        private bool ISExistEmail(string email)
        {

            return _unitWork.GetRepository<Trainer>().GetAll(p => p.Email == email).Any();
        }
        private bool ISExistPhone(string phone)
        {

            return _unitWork.GetRepository<Trainer>().GetAll(p => p.Phone == phone).Any();
        }




        #endregion
    }
}
