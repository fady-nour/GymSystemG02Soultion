using GymSystemG02BLL.Services.Classes;
using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemG02PL.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public IActionResult Index()
        {
            var trainers = _trainerService.GetAllTrainers();
            return View(trainers);
        }
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"]= "Id cannot Be 0 or Negative Number !"; 
                return RedirectToAction(nameof(Index));
            }
            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer == null)
            {
                               TempData["ErrorMessage"] = "Trainer Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }


        #region Edit Trauner
        public IActionResult TrainerEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            var trainer = _trainerService.GetTrainerToUpdate(id);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public IActionResult TrainerEdit([FromRoute] int Id, TrainerToUpdateViewModel trainerToUpdateView)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Feilds");
                return View(trainerToUpdateView);
            }
            bool Result = _trainerService.UpdateTrainer(Id, trainerToUpdateView);
            if (Result)
            {
                TempData["SuccsessMessage"] = "Member Updated Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Update member";
            }
            return RedirectToAction(nameof(Index));

        }
        #endregion
        #region  Delete Member
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TrainerId = id;
            ViewBag.TrainerName = trainer.Name;
            return View();

        }
        public IActionResult ConfirmDeleteTrainer(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            bool Result = _trainerService.DeleteTrainer(id);
            if (Result)
            {
                TempData["SuccsessMessage"] = "Member Deleted Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Delete member";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region create Trainer
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateTrainer(CreateTrainerViewModel  createTrainerViewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Feilds");
                return View(nameof(Create), createTrainerViewModel);



            }


            bool Result = _trainerService.CreateTrainer(createTrainerViewModel);
            if (Result)
            {
                TempData["SuccsessMessage"] = "Member created Successfuly";

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create member";

            }

            return RedirectToAction(nameof(Index));

        }

        #endregion
    }
}
