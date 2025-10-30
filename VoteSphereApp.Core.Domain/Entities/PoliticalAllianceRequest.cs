using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class PoliticalAllianceRequest
    {
        public required Guid RequesterId { get; set; }
        public PoliticalParty? Requester { get; set; }
        public required Guid RequestedId { get; set; }
        public PoliticalParty? Requested { get; set; }
        public required AllianceRequestStatus Status { get; set; } = AllianceRequestStatus.PENDING;
    }
}
