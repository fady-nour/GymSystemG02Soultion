using GymSystemG02BLL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        bool CreateTrainer(CreateTrainerViewModel createdTrainer);

        TrainerViewModel GetTrainerDetails(int Id);
        TrainerToUpdateViewModel GetTrainerToUpdate(int TrainerId);
        bool UpdateTrainer(int TrainerId, TrainerToUpdateViewModel updatTrainer);
        bool DeleteTrainer(int TrainerId);
    }
}
