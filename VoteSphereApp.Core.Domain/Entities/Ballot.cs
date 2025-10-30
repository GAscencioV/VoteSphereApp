using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class Ballot : AuditableBaseEntity
    {
        public Guid? PoliticalPartyId { get; set; }
        public PoliticalParty? PoliticalParty { get; set; }
        public Guid? ElectivePositionId { get; set; }
        public ElectivePosition? ElectivePosition { get; set; }
        public Guid? CandidateId { get; set; }
        public Candidate? Candidate { get; set; }
        public ICollection<Vote> votes { get; set; }
    }
}
