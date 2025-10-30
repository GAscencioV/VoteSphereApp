using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class PoliticalLeaderAssignment : AuditableBaseEntity
    {
        public required Guid PoliticalPartyId { get; set; }
        public PoliticalParty PoliticalParty { get; set; }
        public required Guid UserId { get; set; }
        public User User { get; set; }

    }
}
