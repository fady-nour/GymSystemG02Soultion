using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.ViewModels
{
    public class HealthViewModel
    {
        [Required(ErrorMessage ="Required!")]
        [Range(1,300,ErrorMessage ="Height Must be Range Between 1 and 300 cm !")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Height { get; set; }
        [Required(ErrorMessage = "Required!")]
        [Range(1, 500, ErrorMessage = "Weight Must be Range Between 1 and 500 Kg !")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal weight { get; set; }
        [Required(ErrorMessage = "Required!")]
       [StringLength(3,ErrorMessage ="Blood Type Must be 2 or 3 Chars !")]
        public string? BloodType  { get; set; }

        public string? Note { get; set; }
    }
}
