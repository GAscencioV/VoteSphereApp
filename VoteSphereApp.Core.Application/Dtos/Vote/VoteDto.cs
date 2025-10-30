using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Ballot;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.Election;

namespace VoteSphereApp.Core.Application.Dtos.Vote
{
    public class VoteDto : BaseDto
    {
        public string CitizenId { get; set; }
        public CitizenDto? Citizen { get; set; }
        public string ElectionId { get; set; }
        public ElectionDto? Election { get; set; }
        public ICollection<BallotDto>? Ballots { get; set; }
        public ICollection<string>? BallotsId { get; set; }
    }
}
