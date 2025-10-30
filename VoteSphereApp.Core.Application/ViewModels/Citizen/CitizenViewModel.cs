using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.ViewModels.Citizen
{
    public class CitizenViewModel
    {
        public required string Id { get; set; }
        public bool IsActive { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string DNI { get; set; }
    }
}
