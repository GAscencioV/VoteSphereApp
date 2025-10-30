using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectionPoliticalParties;
using VoteSphereApp.Core.Application.Dtos.ElectionPosition;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;

namespace VoteSphereApp.Core.Application.Dtos.Election
{
    public class ElectionDto : BaseDto
    {
        public required string Name { get; set; }
        public required DateTime Date { get; set; }
        public ICollection<ElectionPoliticalPartiesDto>? PoliticalParties { get; set; }
        public ICollection<ElectionPositionDto>? ElectionPositions { get; set; }
    }
}
