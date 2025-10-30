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
    public class VoteRepository : BaseRepository<Vote>, IVoteRepository
    {
        private readonly ApplicationDbContext _context;

        public VoteRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Vote> CreateWithIncludesAsync(Vote entity, ICollection<string> includesIds)
        {
            entity.Ballots = await _context.Set<Ballot>().Where(b => includesIds.Contains(b.Id.ToString())).ToListAsync();

            await _context.Set<Vote>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Vote> GetByCitizenInElection(Guid citizenId, Guid electionId)
        {
            return await _context.Set<Vote>().FirstOrDefaultAsync(v => v.CitizenId == citizenId && v.ElectionId == electionId);
        }
    }
}
