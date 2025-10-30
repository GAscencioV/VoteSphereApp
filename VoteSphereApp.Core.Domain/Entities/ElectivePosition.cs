using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class ElectivePosition : AuditableBaseEntity
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public ICollection<Candidate>? Candidates { get; set; }
        public ICollection<ElectionPosition>? ElectionPositions { get; set; }
        public ICollection<ElectivePositionAssignment>? ElectivePositionAssignments { get; set; }
        public ICollection<Ballot>? Ballots { get; set; }
    }
}
