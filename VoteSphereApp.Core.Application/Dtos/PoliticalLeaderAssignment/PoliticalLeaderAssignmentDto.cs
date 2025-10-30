using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Dtos.User;

namespace VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment
{
    public class PoliticalLeaderAssignmentDto : BaseDto
    {
        public Guid PoliticalPartyId { get; set; }
        public PoliticalPartyDto? PoliticalParty { get; set; }
        public Guid UserId { get; set; }
        public UserDto? User { get; set; }
    }
}
