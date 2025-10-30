using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Domain.Interfaces
{
    public interface IVoteRepository : IBaseRepository<Vote>
    {
        Task<Vote> GetByCitizenInElection(Guid citizenId, Guid electionId);
        Task<Vote> CreateWithIncludesAsync(Vote entity, ICollection<string> includesIds);

    }
}
