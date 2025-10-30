using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Domain.Interfaces
{
    public interface ICandidateRepository : IBaseRepository<Candidate>
    {
        Task<ICollection<Candidate>> GetAllActiveWithPositionAsync();
        Task<ICollection<Candidate>> GetAllActiveWithoutPositionAsync();
        Task<ICollection<Candidate>> GetAllByPoliticalPartyId(string id);
    }
}
