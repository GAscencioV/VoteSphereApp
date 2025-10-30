using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;

namespace VoteSphereApp.Core.Application.Dtos.Election
{
    public class ElectionErrorDto
    {
        public required PoliticalPartyDto PoliticalParty { get; set; }
        public required ElectivePositionDto MissingElectivePosition { get; set; }
    }
}
