using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.ViewModels
{
    public class UpdatePlanViewModel
    {
        public string PlanName { get; set; } = null!;
        [Required(ErrorMessage = "Required")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 200 characters.")]
        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "Required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; } = null!;
        [Required(ErrorMessage = "Required")]
        [Range(1, 10000, ErrorMessage = "Plan must be greater than 1 and 100000 days.")]
        public decimal Price { get; set; }
    }
}
