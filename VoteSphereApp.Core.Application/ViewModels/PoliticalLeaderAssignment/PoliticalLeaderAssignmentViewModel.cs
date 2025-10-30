using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Dtos.User;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.User;

namespace VoteSphereApp.Core.Application.ViewModels.PoliticalLeaderAssignment
{
    public class PoliticalLeaderAssignmentViewModel
    {
        public required string Id { get; set; }
        public bool IsActive { get; set; }
        public Guid PoliticalPartyId { get; set; }
        public PoliticalPartyViewModel? PoliticalParty { get; set; }
        public Guid UserId { get; set; }
        public UserViewModel? User { get; set; }
    }
}
