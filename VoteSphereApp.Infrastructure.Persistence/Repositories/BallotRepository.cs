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
    public class BallotRepository : BaseRepository<Ballot>, IBallotRepository
    {
        private readonly ApplicationDbContext _context;

        public BallotRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<Ballot>> GetAllByPoliticalPartyIdAsync(string id)
        {
            return await _context.Set<Ballot>()
                .Where(e => e.IsActive && e.PoliticalPartyId.ToString() == id)
                .Include(e => e.Candidate)
                .Include(e => e.ElectivePosition)
                .ToListAsync();
        }

        public override async Task<ICollection<Ballot>> GetAllActiveAsync()
        {
            return await _context.Set<Ballot>()
                .Where(e => e.IsActive)
                .Include(e => e.Candidate)
                .Include(e => e.PoliticalParty)
                .Include(e => e.ElectivePosition)
                .ToListAsync();
        }
    }
}
