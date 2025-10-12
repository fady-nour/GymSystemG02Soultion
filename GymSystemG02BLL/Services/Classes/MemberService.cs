using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.Services.ViewModels;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Entities.Enums;
using GymSystemG02DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Classes
{
    internal class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRpository;
        private readonly IGenericRepository<Membership> _membershipRepository;
        private readonly GymSystemG02DAL.Repositories.Interfaces.IPlanRepository _planRepository;
        private readonly IGenericRepository<HealthRecord> _healthRepository;
        private readonly IGenericRepository<MemberSession> _memberSessionRepository;
        private readonly IGenericRepository<Trainer> _tainerRepository;

        public MemberService(IGenericRepository<Member> memberRpository,IGenericRepository<Membership> membershipRepository
            ,IPlanRepository planRepository,IGenericRepository<HealthRecord> healthRepository,
            IGenericRepository<MemberSession> memberSessionRepository,IGenericRepository<Trainer> tainerRepository)
        {
            _memberRpository = memberRpository;
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _healthRepository = healthRepository;
            _memberSessionRepository = memberSessionRepository;
            _tainerRepository = tainerRepository;
        }

        #region MEmberService


        public bool CreateMembers(CreateMemberViewModel createdMember)
        {
            try
            {
                if (ISExistEmail(createdMember.Email) || ISExistPhone(createdMember.Phone))
                    return false;
                var member = new Member()
                {
                    Name = createdMember.Name,
                    Email = createdMember.Email,
                    Phone = createdMember.Phone,
                    DateOfBirth = createdMember.DateOfBirth,
                    Gender = createdMember.Gender,
                    Address = new Address()
                    {
                        BuildingNumber = createdMember.BuildingNumbers,
                        Street = createdMember.Street,
                        City = createdMember.City,

                    },
                    HealthRecord = new HealthRecord()
                    {
                        Hight = createdMember.HealthViewModel.Height,
                        Weight = createdMember.HealthViewModel.weight,
                        BloodType = createdMember.HealthViewModel.BloodType,
                        Note = createdMember.HealthViewModel.Note,


                    }


                };
                return _memberRpository.Add(member) > 0;
            }
            catch (Exception)
            {
                return false;

            }
        }

        public bool DeleteMember(int MemberId)
        {
            var member = _memberRpository.GetById(MemberId);
            if (member == null) return false;
            var HasActiveMemberSession = _memberSessionRepository.GetAll(p => p.MemberId == MemberId && p.Session.StartDate > DateTime.Now).Any();
            if (HasActiveMemberSession) return false;

            var memberShip= _membershipRepository.GetAll(p => p.MemberId == MemberId);
            try
            {
                if (memberShip.Any())
                {
                    foreach (var membership in memberShip)
                    {
                        _membershipRepository.Delete(membership);
                    }
                }
                return _memberRpository.Delete(member) > 0;
            }

            catch (Exception)
            {
                return false;

            }

            }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            #region First way
            //var Members = _memberRpository.GetAll() ?? [];
            //var MemberViewModels = new List<MemberViewModel>();
            //foreach (var i in Members)
            //{
            //    var memberModel = new MemberViewModel()
            //    {
            //        Id = i.Id,
            //        Name = i.Name,
            //        Email = i.Email,
            //        Phone = i.Phone,
            //        Photo= i.Photo,
            //        Gender = i.Gender.ToString(),
            //    };
            //    MemberViewModels.Add(memberModel);


            //}
            //return MemberViewModels;
            #endregion
            #region Second way
            var Members = _memberRpository.GetAll() ?? [];

            var MemberViewModels = Members.Select(p => new MemberViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Phone= p.Phone,
                Email= p.Email,
                Photo = p.Photo, 
                Gender = p.Gender.ToString(),
            });
            return MemberViewModels ;
     
            #endregion


        }

    

        public HealthRecord GetHealthRecordDetails(int MemberId)
        {
           var MemberHealthRecord=_healthRepository.GetById(MemberId);
            if (MemberHealthRecord == null) return null;
            return new HealthRecord
            {
                BloodType= MemberHealthRecord.BloodType,
                Weight = MemberHealthRecord.Weight,
                Hight= MemberHealthRecord.Hight,
                Note = MemberHealthRecord.Note
           
            };
        }

        public MemberViewModel GetmemberDetails(int MemberId)
        {
            var member = _memberRpository.GetById(MemberId);
            if (member == null) return null;
            var Viewmodel = new MemberViewModel()
            {
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                Photo = member.Photo,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            };
            var ActiveMembership = _membershipRepository.GetAll(p => p.MemberId == MemberId && p.Status == "Active")
                .FirstOrDefault();
            if (ActiveMembership is not null)
            {
                Viewmodel.MembershipEndDate = ActiveMembership.EndDate.ToShortDateString();
                Viewmodel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();

                var plan = _planRepository.GetPlanById(MemberId);
                Viewmodel.PlaneName = plan.Name;

            }
            return Viewmodel;


        }

        public MemberToUpdateViewModel GetMemberToUpdate(int MemberId)
        {
          var member = _memberRpository.GetById(MemberId);
            if (member == null) return null;
            return new MemberToUpdateViewModel()
            { BuildingNumbers = member.Address.BuildingNumber,
                City = member.Address.City,
                Street = member.Address.Street,
                Email = member.Email,
                Name = member.Name,
                Phone = member.Phone,
                Photo = member.Photo,
            };  
        }

        public bool UpdateMember(int MemberId, MemberToUpdateViewModel updateMember)
        {
            try
            {
                if (ISExistEmail(updateMember.Email) || ISExistPhone(updateMember.Phone))
                    return false;
                var member = _memberRpository.GetById(MemberId);
                if (member == null) return false;
    
                member.Email = updateMember.Email;
                member.Phone = updateMember.Phone;
                member.Address.BuildingNumber = updateMember.BuildingNumbers;
                member.Address.Street = updateMember.Street;
                member.Address.City = updateMember.City;
                member.UpdatedAt = DateTime.Now;
                return _memberRpository.update(member) > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion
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
            var trainers = _tainerRepository.GetAll() ?? [];
            if (trainers is null) return null;
            var trainerviewmodels = trainers.Select(x => new TrainerViewModel
            {
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Specialites = x.Specialites,
            });
             return trainerviewmodels;

            #endregion
        }



        #region HelperMethod
        private bool ISExistEmail(string email)
        {

            return _memberRpository.GetAll(p=>p.Email==email).Any();
        }
        private bool ISExistPhone(string phone)
        {

            return _memberRpository.GetAll(p=>p.Email==phone).Any();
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
                return _tainerRepository.Add(trainer) > 0;
            }
            catch (Exception ex)
            {

                return false;
            }



        }

        public TrainerViewModel GetTrainerDetails(int Id)
        {
            var trainer = _tainerRepository.GetById(Id);
            if (trainer == null) return null;
            var trainerviewmodel=new TrainerViewModel()
            {
                Name=trainer.Name,
                Specialites=trainer.Specialites,
                Email=trainer.Email,
                Phone =trainer.Phone,
                DateOfBirth=trainer.DateOfBirth,
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
            };
            return trainerviewmodel;

            
          
        }

        public TrainerToUpdateViewModel GetTrainerToUpdate(int TrainerId)
        {
            var trainer = _tainerRepository.GetById(TrainerId);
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
            var trainer = _tainerRepository.GetById(TrainerId);
            if (trainer is null) return false;
            trainer.Email = updatTrainer.Email;
            trainer.Phone = updatTrainer.Phone;
            trainer.Address.BuildingNumber = updatTrainer.BuildingNumbers;
            trainer.Address.Street = updatTrainer.Street;
            trainer.Address.City = updatTrainer.City;
            trainer.Specialites= updatTrainer.Specialites;
            return _tainerRepository.update(trainer) > 0;


        }

        public bool DeleteTrainer(int TrainerId)
        {
            var trainer = _tainerRepository.GetById(TrainerId);
            if(trainer is null) return false;
            var HasFutureSession=_memberSessionRepository.GetAll(p=>p.Id == TrainerId&&p.Session.StartDate>DateTime.Now).Any();
            if (HasFutureSession) return false;
            return _tainerRepository.Delete(trainer) > 0;

        }



        #endregion
    }
}
