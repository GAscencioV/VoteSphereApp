using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;

namespace VoteSphereApp.Core.Application.Dtos.Candidate
{
    public class CandidateDto : BaseDto
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string ProfileImage { get; set; }
        public string? ElectivePositionId { get; set; }
        public ElectivePositionDto? ElectivePosition { get; set; }
        public string PoliticalPartyId { get; set; }
        public PoliticalPartyDto? PoliticalParty { get; set; }

    }
}
