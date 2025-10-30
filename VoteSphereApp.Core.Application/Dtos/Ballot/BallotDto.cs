using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Candidate;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Dtos.Vote;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Dtos.Ballot
{
    public class BallotDto : BaseDto
    {
        public string? PoliticalPartyId { get; set; }
        public PoliticalPartyDto? PoliticalParty { get; set; }
        public string? ElectivePositionId { get; set; }
        public ElectivePositionDto? ElectivePosition { get; set; }
        public string? CandidateId { get; set; }
        public CandidateDto? Candidate { get; set; }
        public ICollection<VoteDto>? Votes { get; set; }
    }
}
