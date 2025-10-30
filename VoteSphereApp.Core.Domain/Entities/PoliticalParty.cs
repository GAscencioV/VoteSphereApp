using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class PoliticalParty : AuditableBaseEntity
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string Acronym { get; set ; }
        public required string Logo { get; set; }
        public ICollection<User>? Users { get; set; }
        public ICollection<Candidate>? Candidates { get; set; }
        public ICollection<PoliticalLeaderAssignment>? PoliticalLeaderAssignments { get; set; }
        public ICollection<ElectionPoliticalParties>? Elections { get; set; }
        public ICollection<Ballot>? Ballots { get; set; }
        public ICollection<PoliticalAllianceRelationship>? PoliticalAllianceRelationships { get; set; }
        public ICollection<PoliticalAllianceRelationship>? PoliticalAllianceRelationshipsAccepted { get; set; }
        public ICollection<PoliticalAllianceRequest>? PoliticalAllianceRequestsSent { get; set; }
        public ICollection<PoliticalAllianceRequest>? PoliticalAllianceRequestsReceived { get; set; }

    }
}
