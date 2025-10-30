using Microsoft.AspNetCore.Http;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.ViewModels.Vote;
using VoteSphereApp.Core.Application.Helpers;

namespace VoteSphereApp.Presentation.WebApp.Middlewares
{
    public class SessionVote : ISessionVote
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionVote(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public VoteViewModel? GetSessionVote()
        {
            VoteViewModel? voteViewModel = _httpContextAccessor.HttpContext?
                .Session.Get<VoteViewModel>("Vote");

            if (voteViewModel == null)
            {
                return null;
            }

            return voteViewModel;
        }
    }
}
