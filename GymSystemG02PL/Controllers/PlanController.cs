using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels;
using GymSystemG02DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemG02PL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanServices _planServices;

        public PlanController(IPlanServices planServices)
        {
            _planServices = planServices;
        }
        #region GetAllPlan
        public IActionResult Index()
        {
            var Plans = _planServices.GetAllPlans();
            return View(Plans);
        }
        #endregion

        #region Get details
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Cannot be 0 or Negative Number ";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planServices.GetPlanById(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        #endregion

        #region Edit Plan
        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Cannot 0 or less than 0";
                return RedirectToAction(nameof(Index));

            }
            var plan = _planServices.GetPlanToUpdate(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));

            }
            return View(plan);
        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel updatePlanViewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataWrong", "Check Data Again!");
                return View(updatePlanViewModel);
            }
            var res = _planServices.UopdatePlan(id, updatePlanViewModel);
            if (!res)
            {
                TempData["ErrorMessage"] = "Failed To Update!";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Update Successfully";
            return RedirectToAction(nameof(Index));


        }
        #endregion
        #region  Soft Delete
        public IActionResult Activate(int id)
        {
            var res = _planServices.TogglePlanStatus(id);
            if (res)
            {
                TempData["SuccessMessage"] = "Plan Statues Change Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Statues!";
                return RedirectToAction(nameof(Index));
            }

        }

        #endregion
    }
}