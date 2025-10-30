using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class ElectivePositionAssignment : AuditableBaseEntity
    {
        public Guid CandidateId { get; set; }
        public Candidate? Candidate { get; set; }
        public Guid ElectivePositionId { get; set; }
        public ElectivePosition? ElectivePosition { get; set; }
    }
}
