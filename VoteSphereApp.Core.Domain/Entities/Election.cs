using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class Election : AuditableBaseEntity
    {
        public required string Name { get; set; }
        public required DateTime Date { get; set; }
        public ICollection<ElectionPoliticalParties>? PoliticalParties { get; set; }
        public ICollection<ElectionPosition>? ElectionPositions { get; set; }
        public ICollection<Vote>? Votes { get; set; }
    }
}
