using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;

namespace VoteSphereApp.Core.Application.ViewModels.PoliticalParty
{
    public class CreatePoliticalPartyViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; } = true;
        [Required(ErrorMessage = "Must to enter a Name")]
        [DataType(DataType.Text)]
        public required string Name { get; set; }
        [DataType(DataType.Text)]
        public required string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Must to enter a Acronym")]
        [DataType(DataType.Text)]
        public required string Acronym { get; set; }
        [Required(ErrorMessage = "Must to upload a logo image.")]
        [DataType(DataType.Upload)]
        public IFormFile? Logo { get; set; }
        //public ICollection<PoliticalLeaderAssignmentDto>? PoliticalLeaderAssignments { get; set; }
        //public ICollection<Election>? Elections { get; set; }
        //public ICollection<PoliticalAllianceRelationship>? PoliticalAllianceRelationships { get; set; }
        //public ICollection<PoliticalAllianceRelationship>? PoliticalAllianceRelationshipsAccepted { get; set; }
        //public ICollection<PoliticalAllianceRequest>? PoliticalAllianceRequestsSent { get; set; }
        //public ICollection<PoliticalAllianceRequest>? PoliticalAllianceRequestsReceived { get; set; }
    }
}
