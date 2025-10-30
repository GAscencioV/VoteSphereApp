using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.PoliticalAllianceRelationship;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IPoliticalAllianceRelationshipService : IBaseService<PoliticalAllianceRelationshipDto, PoliticalAllianceRelationship>
    {
        Task<Result<ICollection<PoliticalAllianceRelationshipDto>>> GetAllRelatedToId(string id);
    }
}
