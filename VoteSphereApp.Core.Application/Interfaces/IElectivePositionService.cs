using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IElectivePositionService : IBaseService<ElectivePositionDto, ElectionPosition>
    {
    }
}
