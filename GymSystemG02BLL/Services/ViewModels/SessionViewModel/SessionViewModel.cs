using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.ViewModels.SessionViewModel
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TrainerName { get; set; } = null!;
        public int Capacity { get; set; }
        public int AvaliableSlot { get; set; }
        public string CategoryName { get; set; } = null!;
        #region Computed property 
        public string DataeDisply => $"{StartDate :MMM dd ,yyyy}";
        public string TimeRangeDisply => $"{StartDate :hh :mm tt} - {EndDate:hh:mm tt}";
        public TimeSpan Duration => EndDate - StartDate;
        public string Status { get
            {
                if(StartDate>DateTime.Now)
                {
                    return "Upcoming";
                }
                else if(StartDate<= DateTime.Now && EndDate<DateTime.Now)
                {
                    return "Completed";
                }
                else
                {
                    return "Ongoing";
                }


            }
        }

        #endregion
    }
}
