using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.ElectivePosition;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;

namespace VoteSphereApp.Core.Application.ViewModels.Candidate
{
    public class CandidateViewModel
    {
        public required string Id { get; set; }
        public bool IsActive { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string ProfileImage { get; set; }
        public string? ElectivePositionId { get; set; }
        public ElectivePositionViewModel? ElectivePosition { get; set; }
        public string PoliticalPartyId { get; set; }
        public PoliticalPartyViewModel? PoliticalParty { get; set; }
    }
}
