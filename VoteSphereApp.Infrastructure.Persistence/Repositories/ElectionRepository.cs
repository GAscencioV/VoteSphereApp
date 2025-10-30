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
    public class ElectionRepository : BaseRepository<Election>, IElectionRepository
    {
        private readonly ApplicationDbContext _context;

        public ElectionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Election> GetActiveElection()
        {
            return await _context.Set<Election>().FirstOrDefaultAsync(e => e.IsActive);
        }

        public override async Task<ICollection<Election>> GetAllAsync()
        {
            return await _context.Set<Election>()
                .Include(e => e.PoliticalParties)
                    .ThenInclude(pp => pp.PoliticalParty)
                .Include(e => e.ElectionPositions)
                .ToListAsync();
        }
    }
}
