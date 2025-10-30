using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Domain.Interfaces
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<ICollection<User>> GetAllWithoutPoliticalPartyAsync();
        Task<ICollection<User>> GetAllWithPoliticalPartyAsync();
    }
}
