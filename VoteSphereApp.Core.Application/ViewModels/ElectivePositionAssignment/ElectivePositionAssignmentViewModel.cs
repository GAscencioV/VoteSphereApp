using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.ViewModels.ElectivePositionAssignment
{
    public class ElectivePositionAssignmentViewModel
    {
        public string? Id { get; set; }
        [Required(ErrorMessage = "Must to select a User.")]
        public required string CandidateId { get; set; }
        [Required(ErrorMessage = "Must to select a Elective Position.")]
        public required string ElectivePositionId { get; set; }
    }
}
