using GymSystemG02BLL.Services.AttachmentService;
using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels;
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
    public class MemberService : IMemberService
    {
        private readonly IUnitWork _unitWork;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitWork unitWork ,IAttachmentService attachmentService)
        {
           _unitWork = unitWork;
            _attachmentService = attachmentService;
        }

        #region MEmberService


        public bool CreateMembers(CreateMemberViewModel createdMember)
        {
            try
            {
                if (ISExistEmail(createdMember.Email) || ISExistPhone(createdMember.Phone))
                    return false;
                var photoName=_attachmentService.Upload("member",createdMember.PhotoFile);
                if(string.IsNullOrEmpty(photoName)) return false;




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
                member.Photo = photoName;
                _unitWork.GetRepository<Member>().Add(member);
                var iscreated= _unitWork.saveChanges() > 0;
                if (!iscreated)
                {
                    _attachmentService.Delete(photoName, "member");
                    return false;
                }
                return iscreated;
            }
            catch (Exception)
            {
                return false;

            }
        }

        public bool DeleteMember(int MemberId)
        {
            var MemberRepo = _unitWork.GetRepository<Member>();
            var MemberSessionRepo = _unitWork.GetRepository<MemberSession>();
            var MemberShipRepo = _unitWork.GetRepository<Membership>();
            var member = MemberRepo.GetById(MemberId);
            if (member == null) return false;
            //var HasActiveMemberSession = MemberSessionRepo.GetAll(p => p.MemberId == MemberId && p.Session.StartDate > DateTime.Now).Any();
            var SessionIds = _unitWork.GetRepository<MemberSession>().GetAll(p => p.MemberId == MemberId).Select(e => e.SessionId);


            var HasActiveMemberSession = _unitWork.GetRepository<Session>().
                GetAll(p => SessionIds.Contains(p.Id) && p.StartDate > DateTime.Now).Any();
            if (HasActiveMemberSession) return false;

            var memberShip= MemberShipRepo.GetAll(p => p.MemberId == MemberId);
            try
            {
                if (memberShip.Any())
                {
                    foreach (var membership in memberShip)
                    {
                        MemberShipRepo.Delete(membership);
                    }
                }
                MemberRepo.Delete(member);
              var isDeleted=  _unitWork.saveChanges() > 0;
                if (isDeleted)
                {
                    _attachmentService.Delete(member.Photo, "member");
                   
                }
                return isDeleted;
                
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
            var Members = _unitWork.GetRepository<Member>().GetAll() ?? [];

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

    

        public HealthViewModel GetHealthRecordDetails(int MemberId)
        {
           var MemberHealthRecord=_unitWork.GetRepository
                <HealthRecord>().GetById(MemberId);
            if (MemberHealthRecord == null) return null;
            return new HealthViewModel
            {
                BloodType= MemberHealthRecord.BloodType,
                weight = MemberHealthRecord.Weight,
                Height= MemberHealthRecord.Hight,
                Note = MemberHealthRecord.Note
           
            };
        }

        public MemberViewModel GetmemberDetails(int MemberId)
        {
            var member = _unitWork.GetRepository<Member>().GetById(MemberId);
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
            var ActiveMembership = _unitWork.GetRepository<Membership>().GetAll(p => p.MemberId == MemberId && p.Status == "Active")
                .FirstOrDefault();
     
            if (ActiveMembership is not null)
            {
                Viewmodel.MembershipEndDate = ActiveMembership.EndDate.ToShortDateString();
                Viewmodel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();

                var plan = _unitWork.GetRepository<Plan>().GetById(ActiveMembership.PlanId);
                Viewmodel.PlaneName = plan?.Name;

            }
            return Viewmodel;


        }

        public MemberToUpdateViewModel GetMemberToUpdate(int MemberId)
        {
          var member = _unitWork.GetRepository<Member>().GetById(MemberId);
            if (member == null) return null;
            return new MemberToUpdateViewModel()
            { BuildingNumbers = member.Address.BuildingNumber,
                id = member.Id,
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
                //if (ISExistEmail(updateMember.Email) || ISExistPhone(updateMember.Phone))
                //    return false;
                var EmailExist = _unitWork.GetRepository<Member>().GetAll(p => p.Email == updateMember.Email && p.Id != MemberId);
                var  PhoneExist = _unitWork.GetRepository<Member>().GetAll(p => p.Phone == updateMember.Phone && p.Id != MemberId);
                if (EmailExist.Any() || PhoneExist.Any())
                    return false;
                var member = _unitWork.GetRepository<Member>().GetById(MemberId);
                if (member == null) return false;
    
                member.Email = updateMember.Email;
                member.Phone = updateMember.Phone;
                member.Address.BuildingNumber = updateMember.BuildingNumbers;
                member.Address.Street = updateMember.Street;
                member.Address.City = updateMember.City;
                member.UpdatedAt = DateTime.Now;
                _unitWork.GetRepository<Member>().update(member);
                    return _unitWork.saveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion
       


        #region HelperMethod
        private bool ISExistEmail(string email)
        {

            return _unitWork.GetRepository<Member>().GetAll(p=>p.Email==email).Any();
        }
        private bool ISExistPhone(string phone)
        {
            return _unitWork.GetRepository<Member>().GetAll(p => p.Phone == phone).Any();
        }





        #endregion

    }
}
