using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;

namespace VoteSphereApp.Core.Domain.Entities
{
    public class ElectionPosition : AuditableBaseEntity
    {
        public Guid ElectionId { get; set; }
        public Election? Election { get; set; }
        public Guid ElectivePositionId { get; set; }
        public ElectivePosition? ElectivePosition { get; set; }
    }
}
