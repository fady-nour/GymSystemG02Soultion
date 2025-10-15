using GymSystemG02BLL.Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Interfaces
{
    public interface IPlanServices
    {
        IEnumerable<PlanViewModel> GetAllPlans();
        PlanViewModel? GetPlanById(int Id);
        UpdatePlanViewModel? GetPlanToUpdate(int Id);
        bool UopdatePlan(int Id, UpdatePlanViewModel updatedPlan);
        bool TogglePlanStatus(int Id)-;


    }
}
