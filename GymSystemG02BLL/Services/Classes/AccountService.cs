using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels.AccountViewModel;
using GymSystemG02DAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Classes
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public ApplicationUser ValidateUser(LoginViewModel loginVM)
        {
            var User =_userManager.FindByEmailAsync(loginVM.Email).Result;
            if (User == null) return null;
            var IsPassValid=_userManager.CheckPasswordAsync(User,loginVM.Password).Result;
            return IsPassValid? User : null;

        }
    }
}
