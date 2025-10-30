using VoteSphereApp.Core.Application.Helpers;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.ViewModels.User;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Presentation.WebApp.Middlewares
{
    public class UserSession : IUserSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserSession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool HasUser()
        {
            UserViewModel? userViewModel = _httpContextAccessor.HttpContext?
                .Session.Get<UserViewModel>("User");

            if (userViewModel == null)
            {
                return false;
            }

            return true;
        }

        public UserViewModel? GetUserSession()
        {
            UserViewModel? userViewModel = _httpContextAccessor.HttpContext?
                .Session.Get<UserViewModel>("User");

            if (userViewModel == null)
            {
                return null;
            }

            return userViewModel;
        }

        public bool IsAdmin()
        {
            UserViewModel? userViewModel = _httpContextAccessor.HttpContext?
                .Session.Get<UserViewModel>("User");

            if (userViewModel == null)
            {
                return false;
            }

            return userViewModel.Role == Role.ADMIN;
        }

        public bool IsPoliticalLeader()
        {
            UserViewModel? userViewModel = _httpContextAccessor.HttpContext?
                .Session.Get<UserViewModel>("User");

            if (userViewModel == null)
            {
                return false;
            }

            return userViewModel.Role == Role.POLITICAL_LEADER;
        }
    }
}
