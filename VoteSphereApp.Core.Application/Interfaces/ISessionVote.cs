using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.ViewModels.User;
using VoteSphereApp.Core.Application.ViewModels.Vote;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface ISessionVote
    {
        VoteViewModel? GetSessionVote();
    }
}
