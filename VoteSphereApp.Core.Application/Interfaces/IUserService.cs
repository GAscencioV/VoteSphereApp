using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.Dtos.User;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IUserService : IBaseService<UserDto, User>
    {
        Task<Result<ICollection<UserDto>>> GetAllWithoutPoliticalParty();
        Task<Result<ICollection<UserDto>>> GetAllWithPoliticalParty();
        Task<Result<UserDto>> AssignPoliticalParty(PoliticalLeaderAssignmentDto leaderAssignmentDto);
        Task<Result<UserDto>> UnassignPoliticalParty(UserDto userDto);
    }
}
