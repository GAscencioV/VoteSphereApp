using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class PoliticalAllianceRelationship : AuditableBaseEntity
    {
        public Guid MainPoliticalPartyId { get; set; }
        public PoliticalParty? MainPoliticalParty { get; set; }
        public Guid InvitedPoliticalPartyId { get; set; }
        public PoliticalParty? InvitedPoliticalParty { get; set; }
        public required AllianceRequestStatus Status { get; set; } = AllianceRequestStatus.PENDING;
        public DateTime ProcessDate { get; set; } = DateTime.Now;

    }
}
