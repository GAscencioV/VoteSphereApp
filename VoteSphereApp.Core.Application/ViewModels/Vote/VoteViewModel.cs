using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Ballot;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.Election;
using VoteSphereApp.Core.Application.ViewModels.Ballot;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.Election;

namespace VoteSphereApp.Core.Application.ViewModels.Vote
{
    public class VoteViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; } = true;
        public string CitizenId { get; set; }
        public CitizenViewModel? Citizen { get; set; }
        public string ElectionId { get; set; }
        public ElectionViewModel? Election { get; set; }
        public ICollection<BallotViewModel>? Ballots { get; set; }
        public ICollection<string>? BallotsId { get; set; }
    }
}
