using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class Candidate : AuditableBaseEntity
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string ProfileImage { get; set; }
        public Guid? ElectivePositionId { get; set; }
        public ElectivePosition? ElectivePosition { get; set; }
        public Guid PoliticalPartyId { get; set; }
        public PoliticalParty? PoliticalParty { get; set; }

        public ICollection<ElectivePositionAssignment>? ElectivePositionAssignments {  get; set; }
        public ICollection<Ballot>? Ballots {  get; set; }
    }
}
