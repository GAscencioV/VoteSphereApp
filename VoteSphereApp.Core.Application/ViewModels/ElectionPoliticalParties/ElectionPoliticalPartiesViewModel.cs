using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Election;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.Election;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;

namespace VoteSphereApp.Core.Application.ViewModels.ElectionPoliticalParties
{
    public class ElectionPoliticalPartiesViewModel
    {
        public string ElectionId { get; set; }
        public ElectionViewModel? Election { get; set; }
        public string PoliticalPartyId { get; set; }
        public PoliticalPartyViewModel? PoliticalParty { get; set; }
    }
}
