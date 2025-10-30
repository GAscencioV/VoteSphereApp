using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Application.Dtos.PoliticalAllianceRelationship
{
    public class PoliticalAllianceRelationshipDto : BaseDto
    {
        public required string MainPoliticalPartyId { get; set; }
        public PoliticalPartyDto? MainPoliticalParty { get; set; }
        public required string InvitedPoliticalPartyId { get; set; }
        public PoliticalPartyDto? InvitedPoliticalParty { get; set; }
        public required AllianceRequestStatus Status { get; set; } = AllianceRequestStatus.PENDING;
        public DateTime? ProcessDate { get; set; } = DateTime.Now;
    }
}
