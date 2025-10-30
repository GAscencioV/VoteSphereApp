using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Dtos.ElectivePositionAssignment
{
    public class ElectivePositionAssignmentDto : BaseDto
    {
        public required string CandidateId { get; set; }
        public required string ElectivePositionId { get; set; }
    }
}
