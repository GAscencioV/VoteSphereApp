using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class Vote : AuditableBaseEntity
    {
        public Guid CitizenId { get; set; }
        public Citizen? Citizen { get; set; }
        public Guid ElectionId { get; set; }
        public Election? Election { get; set; }
        public ICollection<Ballot>? Ballots { get; set; }
    }
}
