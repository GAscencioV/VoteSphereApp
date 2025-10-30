using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Election;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;

namespace VoteSphereApp.Core.Application.Dtos.ElectionPoliticalParties
{
    public class ElectionPoliticalPartiesDto
    {
        public string ElectionId { get; set; }
        public ElectionDto? Election { get; set; }
        public string PoliticalPartyId { get; set; }
        public PoliticalPartyDto? PoliticalParty { get; set; }
    }
}
