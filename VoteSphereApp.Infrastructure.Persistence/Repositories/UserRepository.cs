using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;
using VoteSphereApp.Infrastructure.Persistence.Context;

namespace VoteSphereApp.Infrastructure.Persistence.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<User>> GetAllWithoutPoliticalPartyAsync()
        {
            return await _context.Set<User>()
                .Where(u => 
                    u.Role == Core.Domain.Enums.Role.POLITICAL_LEADER && 
                    u.PoliticalPartyId == null)
                .ToListAsync();
        }

        public async Task<ICollection<User>> GetAllWithPoliticalPartyAsync()
        {
            return await _context.Set<User>().Include(u => u.PoliticalParty)
                .Where(u =>
                    u.Role == Core.Domain.Enums.Role.POLITICAL_LEADER &&
                    u.PoliticalPartyId != null)
                .ToListAsync();
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _context.Set<User>()
                .Include(u => u.PoliticalLeaderAssignments)
                .FirstOrDefaultAsync(u => u.UserName.ToLower() == username.ToLower());
        }
    }
}
