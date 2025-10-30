using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class User : AuditableBaseEntity
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required Role Role { get; set; }
        public Guid? PoliticalPartyId { get; set; }
        public PoliticalParty? PoliticalParty { get; set; }
        public ICollection<PoliticalLeaderAssignment>? PoliticalLeaderAssignments { get; set; }
    }
}
