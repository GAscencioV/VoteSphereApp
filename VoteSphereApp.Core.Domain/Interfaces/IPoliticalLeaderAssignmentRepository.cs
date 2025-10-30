using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Domain.Interfaces
{
    public interface IPoliticalLeaderAssignmentRepository : IBaseRepository<PoliticalLeaderAssignment>
    {
        Task<PoliticalLeaderAssignment> GetByRelationshipAsync(Guid userId, Guid politicalPartyId);
    }
}
