using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.ViewModels.Election
{
    public class CreateElectionViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        [Required(ErrorMessage = "Must to enter a name")]
        [DataType(DataType.Text)]
        public required string Name { get; set; }
        [Required(ErrorMessage = "Must to select a date")]
        [DataType(DataType.Date)]
        public required DateTime Date { get; set; }
    }
}
