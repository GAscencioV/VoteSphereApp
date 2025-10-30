using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Application.ViewModels.PoliticalAllianceRelationship
{
    public class CreatePoliticalAllianceRelationshipViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public string? MainPoliticalPartyId { get; set; }
        public PoliticalPartyViewModel? MainPoliticalParty { get; set; }
        [Required(ErrorMessage = "Must to provide a Destiny Political Party")]
        public required string InvitedPoliticalPartyId { get; set; }
        public required AllianceRequestStatus Status { get; set; } = AllianceRequestStatus.PENDING;
        public DateTime ProcessDate { get; set; } = DateTime.Now;
    }
}
