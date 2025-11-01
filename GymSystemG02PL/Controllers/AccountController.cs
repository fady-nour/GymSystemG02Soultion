using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels.AccountViewModel;
using GymSystemG02DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemG02PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(IAccountService accountService,SignInManager<ApplicationUser> signInManager)
        {
            _accountService = accountService;
            _signInManager = signInManager;
        }

        #region Login
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]

        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            
            var User =_accountService.ValidateUser(model);
            if (User == null) 
            {
                ModelState.AddModelError("InvalidLogin", "Invalid Email or Password");
                return View(model);


            }
            var res = _signInManager.PasswordSignInAsync(User, model.Password, model.RemeberMe, false).Result;
            if (res.IsNotAllowed)
                ModelState.AddModelError("InvalidLogin", "Account not allowed ");
            if(res.IsLockedOut)
                ModelState.AddModelError("InvalidLogin", "Account is LockedOut ");
            if(res.Succeeded)
                return RedirectToAction("Index", "Home");
            return View(model);





        }
        #endregion
        #region Logout
        [HttpPost]
        public ActionResult Logout()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction("Login");
        }

        #endregion
        #region Acessdenaid
        public ActionResult AccessDenied()
        {
            return View();

        }
        #endregion
    }
}
