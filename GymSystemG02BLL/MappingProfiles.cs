using AutoMapper;
using GymSystemG02BLL.ViewModels.SessionViewModel;
using GymSystemG02DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL
{
    public class MappingProfiles: Profile
    {
       public MappingProfiles() {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest=>dest.CategoryName,options=>options.MapFrom(src=>src.SessionCategory.CategoryName))
                .ForMember(dest=>dest.TrainerName,options=>options.MapFrom(src=>src.SessionTrainer.Name))
                .ForMember(dest=>dest.AvaliableSlot,options=>options.Ignore());
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<UpdateSessionViewModel, Session>().ReverseMap();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>()
                .ForMember(d=>d.Name,p=>p.MapFrom(p=>p.CategoryName));
           
        }

    }
}
