using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.ViewModels.Candidate;
using VoteSphereApp.Core.Application.ViewModels.ElectivePosition;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;

namespace VoteSphereApp.Core.Application.ViewModels.Ballot
{
    public class BallotViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? PoliticalPartyId { get; set; }
        public PoliticalPartyViewModel? PoliticalParty { get; set; }
        public Guid? ElectivePositionId { get; set; }
        public ElectivePositionViewModel? ElectivePosition { get; set; }
        public Guid? CandidateId { get; set; }
        public CandidateViewModel? Candidate { get; set; }
        //public ICollection<VoteViewModel> votes { get; set; }
    }
}
