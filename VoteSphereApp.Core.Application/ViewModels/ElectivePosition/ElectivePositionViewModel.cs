using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectionPosition;
using VoteSphereApp.Core.Application.Dtos.ElectivePositionAssignment;
using VoteSphereApp.Core.Application.ViewModels.ElectionPosition;

namespace VoteSphereApp.Core.Application.ViewModels.ElectivePosition
{
    public class ElectivePositionViewModel
    {
        public required string Id { get; set; }
        public bool IsActive { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public ICollection<ElectionPositionViewModel>? ElectionPositions { get; set; }
        public ICollection<ElectivePositionAssignmentDto>? ElectivePositionAssignments { get; set; }
    }
}
