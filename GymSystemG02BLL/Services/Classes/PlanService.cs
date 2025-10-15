using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.Services.ViewModels;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Classes
{

    public class PlanService : IPlanServices
    {
        private readonly IUnitWork _unitWork;

        public PlanService(IUnitWork unitWork)
        {
            _unitWork = unitWork;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans =_unitWork.GetRepository<Plan>().GetAll();
            if (plans == null) return [];
            return plans.Select(p=>new PlanViewModel()
            {
                Id=p.Id,
                Name=p.Name,
                Description=p.Description,
                Price=p.Price,
                DurationDays=p.DurationDays,
                IsActive=p.IsActive


            });
          
         
        }

        public PlanViewModel? GetPlanById(int Id)
        {
            var plans = _unitWork.GetRepository<Plan>().GetById( Id);
            if (plans == null) return [];
            return new PlanViewModel
            {
                Id=plans.Id,
                Name=plans.Name,
                Description=plans.Description,
                Price=plans.Price,
                DurationDays=plans.DurationDays,
                IsActive=plans.IsActive


            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int Id)
        {
           var plan = _unitWork.GetRepository<Plan>().GetById(Id);
          if(plan == null || plan.IsActive==false||HasActiveMemberships(Id)) return null;
            return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays


            };
         
        }

        public bool TogglePlanStatus(int Id)
        {
            var repo = _unitWork.GetRepository<Plan>();
            var plan =repo.GetById(Id);
            if (plan == null|| HasActiveMemberships(Id)) return false;
            plan.IsActive = plan.IsActive == true?false:true;
   
            plan.UpdatedAt=DateTime.Now;
            try
            {
                repo.update(plan);
                return _unitWork.saveChanges() > 0;

            }
            catch
            {

                return false;
            }

        }



        public bool UopdatePlan(int Id, UpdatePlanViewModel updatedPlan)
        {
            var plan = _unitWork.GetRepository<Plan>().GetById(Id);
            if (plan == null || plan.IsActive == false || HasActiveMemberships(Id)) return false;
            try
            {
                (plan.Name, plan.Description, plan.DurationDays, plan.Price) = (updatedPlan.PlanName, updatedPlan.Description, updatedPlan.DurationDays, updatedPlan.Price);
                _unitWork.GetRepository<Plan>().update(plan);
                    return _unitWork.saveChanges() > 0;
            }
            catch
            {
                return false;
            }
            }
        private bool HasActiveMemberships(int planId)
        {
            var memberships = _unitWork.GetRepository<Membership>().GetAll(m => m.PlanId == planId && m.Status=="Active");
            return memberships.Any();
        }
    }
}
