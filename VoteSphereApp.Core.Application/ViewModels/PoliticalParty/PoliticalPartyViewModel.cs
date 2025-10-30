using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;

namespace VoteSphereApp.Core.Application.ViewModels.PoliticalParty
{
    public class PoliticalPartyViewModel
    {
        public required string Id { get; set; }
        public bool IsActive { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string Acronym { get; set; }
        public required string Logo { get; set; }       
    }
}
