using GymSystemG02DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.ViewModels
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage ="Name Required!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name Must Between 2 and 50 Chars !")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name Can Contain Only letter !")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Email Is Required !")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Invalid Email Format !")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Email Must Be Between 2 and 100 Chars !")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Phone Is Required !")]
        [DataType(DataType.PhoneNumber)]
        [Phone(ErrorMessage = "Invalid Phone Format !")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Phone Must Be Between 2 and 100 Chars !")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "You Must Enter Egyption Number Format")]
        public string Phone { get; set; } = null!;
        [Required(ErrorMessage = "Required !")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "Required !")]
        public Gender Gender { get; set; }

        public int BuildingNumbers { get; set; }
        [Required(ErrorMessage = "Required !")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 and 30 Chars !")]
        public string Street { get; set; } = null!;
        [Required(ErrorMessage = "Required !")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "City Can Contain Only letter !")]
        public string City { get; set; } = null!;
        [Required(ErrorMessage = "Required !")]
        public Specialites Specialites { get; set; }

    }
}
