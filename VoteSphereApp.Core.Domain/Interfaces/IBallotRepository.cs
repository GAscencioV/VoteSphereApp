using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Domain.Interfaces
{
    public interface IBallotRepository : IBaseRepository<Ballot>
    {
        Task<ICollection<Ballot>> GetAllByPoliticalPartyIdAsync(string id);
    }
}
