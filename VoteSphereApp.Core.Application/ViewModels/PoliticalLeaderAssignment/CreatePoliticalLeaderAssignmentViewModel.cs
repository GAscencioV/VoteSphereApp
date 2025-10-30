using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.User;

namespace VoteSphereApp.Core.Application.ViewModels.PoliticalLeaderAssignment
{
    public class CreatePoliticalLeaderAssignmentViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        [Required(ErrorMessage = "Must to select an User")]
        public Guid PoliticalPartyId { get; set; }
        [Required(ErrorMessage = "Must to select a Political Party")]
        public Guid UserId { get; set; }
    }
}
