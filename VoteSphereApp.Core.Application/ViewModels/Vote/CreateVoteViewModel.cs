using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Ballot;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.Election;

namespace VoteSphereApp.Core.Application.ViewModels.Vote
{
    public class CreateVoteViewModel
    {
        public string? Id { get; set; }
        //public bool IsActive { get; set; } = true;
        [Required(ErrorMessage = "Must to enter a valid DNI")]
        public required string DNI { get; set; }
        public string? CitizenId { get; set; }
        public string? ElectionId { get; set; }
        public ICollection<BallotDto>? Ballots { get; set; }
    }
}
