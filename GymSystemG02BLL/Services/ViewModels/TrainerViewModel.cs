using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.ViewModels
{
    public class TrainerViewModel
    { 
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!; 
        public Specialites Specialites { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public string Address { get; set; } = null!;

    }
}
