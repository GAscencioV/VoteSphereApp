
using VoteSphereApp.Core.Application.ViewModels.ElectionPoliticalParties;
using VoteSphereApp.Core.Application.ViewModels.ElectionPosition;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;

namespace VoteSphereApp.Core.Application.ViewModels.Election
{
    public class ElectionViewModel
    {
        public required string Id { get; set; }
        public bool IsActive { get; set; }
        public required string Name { get; set; }
        public required DateTime Date { get; set; }
        public ICollection<ElectionPoliticalPartiesViewModel>? PoliticalParties { get; set; }
        public ICollection<ElectionPositionViewModel>? ElectionPositions { get; set; }
    }
}
