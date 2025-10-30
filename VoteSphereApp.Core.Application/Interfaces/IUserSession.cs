using VoteSphereApp.Core.Application.ViewModels.User;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IUserSession
    {
        UserViewModel? GetUserSession();
        bool HasUser();
        bool IsAdmin();
        bool IsPoliticalLeader();
    }
}
