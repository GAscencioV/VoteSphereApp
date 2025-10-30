using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectionPosition;
using VoteSphereApp.Core.Application.Dtos.ElectivePositionAssignment;

namespace VoteSphereApp.Core.Application.Dtos.ElectivePosition
{
    public class ElectivePositionDto : BaseDto
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public ICollection<ElectionPositionDto>? ElectionPositions { get; set; }
        public ICollection<ElectivePositionAssignmentDto>? ElectivePositionAssignments { get; set; }
    }
}
