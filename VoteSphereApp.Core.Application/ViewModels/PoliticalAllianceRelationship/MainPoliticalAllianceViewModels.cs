using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;

namespace VoteSphereApp.Core.Application.ViewModels.PoliticalAllianceRelationship
{
    public class MainPoliticalAllianceViewModels
    {
        public ICollection<PoliticalAllianceRelationshipViewModel> AllPendings { get; set; } = new List<PoliticalAllianceRelationshipViewModel>();
        public ICollection<PoliticalAllianceRelationshipViewModel> AllSent { get; set; } = new List<PoliticalAllianceRelationshipViewModel>();
        public ICollection<PoliticalAllianceRelationshipViewModel> AllAllies { get; set; } = new List<PoliticalAllianceRelationshipViewModel>();

    }
}
