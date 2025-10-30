using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Application.Dtos.User
{
    public class UserDto : BaseDto
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string UserName { get; set; }
        public string? Password { get; set; }
        public required Role Role { get; set; }
        public string? PoliticalPartyId { get; set; }
        public PoliticalPartyDto? PoliticalParty { get; set; }
        public ICollection<PoliticalLeaderAssignmentDto>? PoliticalLeaderAssignments { get; set; }
    }
}
