using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;

namespace VoteSphereApp.Core.Application.ViewModels.Candidate
{
    public class CreateCandidateViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; } = true; 

        [Required(ErrorMessage = "Must to enter a name.")]
        [DataType(DataType.Text)]
        public required string Name { get; set; }
        [Required(ErrorMessage = "Must to enter a Lastname.")]
        [DataType(DataType.Text)]
        public required string LastName { get; set; }
        [Required(ErrorMessage = "Must to upload a profile image.")]
        [DataType(DataType.Upload)]
        public required IFormFile ProfileImage { get; set; }
        public string? ElectivePositionId { get; set; }
        public string PoliticalPartyId { get; set; } = string.Empty;
    }
}
