using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels.SessionViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystemG02PL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        #region GetAll
        public IActionResult Index()
        {
            var sessions = _sessionService.GetAllSessions();
            return View(sessions);
        }
        #endregion
        #region GetDetails
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMeesage"] = "Id Cannot Be 0 or less";
                return RedirectToAction(nameof(Index));

            }
            var sessions = _sessionService.GetSessionById(id);
            if (sessions == null)
            {
                TempData["ErrorMessage"] = "Session is notFound";
                return RedirectToAction(nameof(Index));

            }
            return View(sessions);

        }
        #endregion
        #region Create Session
        public IActionResult Create()
        {
            LoadDropDownForTrainer();
            LoadDropDownForCategory();
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateSessionViewModel createSessionViewModel)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownForTrainer();
                LoadDropDownForCategory();
                return View(createSessionViewModel);
             
            }
            var res = _sessionService.CreateSession(createSessionViewModel);
            if (!res)
            {
                LoadDropDownForTrainer();
                LoadDropDownForCategory();
                TempData["ErrorMessage"] = "Failed Create Session";
                return View(createSessionViewModel);
            }
            else
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                LoadDropDownForTrainer();
                LoadDropDownForCategory();
                return RedirectToAction("Index");
            }


        }

        #endregion
        #region Edit
        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMeesage"] = "Id Cannot Be 0 or less";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionToUpdate(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session is notFound";
                return RedirectToAction(nameof(Index));
            }
            LoadDropDownForTrainer();
            
            return View(session);
        }
        [HttpPost]
        public IActionResult Edit([FromRoute]int Id,UpdateSessionViewModel updateSessionViewModel)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownForTrainer();
                return View(updateSessionViewModel);
            }
            var res = _sessionService.UpdateSession(updateSessionViewModel, Id);
            if(!res)
            {
                LoadDropDownForTrainer();
                TempData["ErrorMessage"] = "Failed to Update Session";
                return View(updateSessionViewModel);
            }
            else
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
                return RedirectToAction("Index");
            }
        }


        #endregion
        #region Delete
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Cannot be 0 or less!";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionById(id);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Not Found Session !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.SessionId = id;
            return View(session);

        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var res = _sessionService.RemoveSession(id);
            if (res)
            {
                TempData["SuccessMessage"] = "Removed Session Successfyuly";

            }
            else
            {
                TempData["ErrorMessage"] = "Invalid Removed";


            }
            return RedirectToAction(nameof(Index));

        }
        #endregion


        #region HelperMethod
        private void LoadDropDownForTrainer()
        {
            var trainers = _sessionService.GetTrainerForSession();
           
            ViewBag.trainers = new SelectList(trainers, "Id", "Name");
        
        }
        private void LoadDropDownForCategory()
        {
         
            var categories = _sessionService.GetCategoryForSession();
          
            ViewBag.categories = new SelectList(categories, "Id", "Name");
        }

        #endregion
    }
}
