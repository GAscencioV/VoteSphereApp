using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class ElectionPoliticalParties
    {
        public Guid ElectionId { get; set; }
        public Election? Election { get; set; }
        public Guid PoliticalPartyId { get; set; }
        public PoliticalParty? PoliticalParty { get; set; }
    }
}
