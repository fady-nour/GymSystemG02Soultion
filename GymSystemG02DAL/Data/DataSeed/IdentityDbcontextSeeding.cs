using GymSystemG02DAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Data.DataSeed
{
    public class IdentityDbcontextSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole> roleManager,UserManager<ApplicationUser> userManager)
        {
			try
			{
				var HasUser = userManager.Users.Any();
				var HasRole = roleManager.Roles.Any();
				if (HasUser || HasRole) return false;

				if (!HasRole)
				{
					var Role = new List<IdentityRole>()
					{
						new () {Name="SuperAdmin"},
						new () {Name="Admin"}

					};
					foreach (var role in Role)
					{
						if (!roleManager.RoleExistsAsync(role.Name!).Result)
						{
							roleManager.CreateAsync(role).Wait();
						}

					}


				}
				if (!HasUser) 
				{
					var MainAdmin = new ApplicationUser()
					{
						FirstName = "Fady",
						LastName = "Nour",
						UserName = "FadyNour",
						Email = "Fadynour194@gmail.com",
						PhoneNumber = "01280859833"
					};
					userManager.CreateAsync(MainAdmin,"P@ssw0rd").Wait();
					userManager.AddToRoleAsync(MainAdmin,"SuperAdmin").Wait();
					var Admin = new ApplicationUser()
					{
						FirstName = "Yohana",
						LastName = "Maher",
						UserName = "YohanaMaher",
						Email = "YohanaMaher194@gmail.com",
						PhoneNumber = "01005696753"
					};
					userManager.CreateAsync(Admin, "P@ssw0rd").Wait();
					userManager.AddToRoleAsync(Admin, "Admin").Wait();
				
				
				
				}
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine("Seeding Failed "+ex);
				return false;


				
			}

        }

    }
}
