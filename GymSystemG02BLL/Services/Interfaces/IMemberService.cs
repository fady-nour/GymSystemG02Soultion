using GymSystemG02BLL.Services.ViewModels;
using GymSystemG02DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        bool CreateMembers(CreateMemberViewModel createdMember);
        MemberViewModel GetmemberDetails(int Id);
        HealthRecord GetHealthRecordDetails(int MemberId);
        MemberToUpdateViewModel GetMemberToUpdate(int MemberId);
        bool UpdateMember(int MemberId, MemberToUpdateViewModel updateMember);
        bool DeleteMember(int MemberId);
        IEnumerable<TrainerViewModel> GetAllTrainers();
        bool CreateTrainer(CreateTrainerViewModel createdTrainer);

        TrainerViewModel GetTrainerDetails(int Id);
        TrainerToUpdateViewModel GetTrainerToUpdate(int TrainerId);
        bool UpdateTrainer(int TrainerId, TrainerToUpdateViewModel updatTrainer);
        bool DeleteTrainer(int TrainerId);
    }
}
