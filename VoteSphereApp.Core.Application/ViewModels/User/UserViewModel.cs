using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Application.ViewModels.User
{
    public class UserViewModel
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string UserName { get; set; }
        public required Role Role { get; set; }
        public string? PoliticalPartyId { get; set; }
        public PoliticalPartyViewModel? PoliticalParty { get; set; }
        [JsonIgnore]
        public ICollection<PoliticalLeaderAssignmentViewModel>? PoliticalLeaderAssignments { get; set; }
    }
}
