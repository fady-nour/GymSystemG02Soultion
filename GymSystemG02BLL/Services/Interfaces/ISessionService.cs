using GymSystemG02BLL.ViewModels.SessionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        SessionViewModel GetSessionById(int id);
        bool CreateSession(CreateSessionViewModel createSession);
        UpdateSessionViewModel? GetSessionToUpdate(int  SessionId);
        bool UpdateSession(UpdateSessionViewModel updateSession,int Id);
        bool RemoveSession(int SessionId);
        IEnumerable<TrainerSelectViewModel> GetTrainerForSession();
        IEnumerable<CategorySelectViewModel> GetCategoryForSession();
    }
}
