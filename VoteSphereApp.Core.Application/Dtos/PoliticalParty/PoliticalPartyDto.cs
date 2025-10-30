using VoteSphereApp.Core.Application.Dtos.ElectionPoliticalParties;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;

namespace VoteSphereApp.Core.Application.Dtos.PoliticalParty
{
    public class PoliticalPartyDto : BaseDto
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string Acronym { get; set; }
        public required string Logo { get; set; }
        public ICollection<PoliticalLeaderAssignmentDto>? PoliticalLeaderAssignments { get; set; }
        public ICollection<ElectionPoliticalPartiesDto>? Elections { get; set; }
        //public ICollection<PoliticalAllianceRelationship>? PoliticalAllianceRelationships { get; set; }
        //public ICollection<PoliticalAllianceRelationship>? PoliticalAllianceRelationshipsAccepted { get; set; }
        //public ICollection<PoliticalAllianceRequest>? PoliticalAllianceRequestsSent { get; set; }
        //public ICollection<PoliticalAllianceRequest>? PoliticalAllianceRequestsReceived { get; set; }
    }
}
