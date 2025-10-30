using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.ViewModels.Vote
{
    public class ValidateDNIViewModel
    {
        public string? Id { get; set; }
        [Required(ErrorMessage = "Must to enter a valid DNI")]
        [DataType(DataType.Text)]
        public required string DNI { get; set; }
    }
}
