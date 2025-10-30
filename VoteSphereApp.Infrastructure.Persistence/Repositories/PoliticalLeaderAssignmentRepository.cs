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
    public class PoliticalLeaderAssignmentRepository : BaseRepository<PoliticalLeaderAssignment>, IPoliticalLeaderAssignmentRepository
    {
        private readonly ApplicationDbContext _context;

        public PoliticalLeaderAssignmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<ICollection<PoliticalLeaderAssignment>> GetAllAsync()
        {
            return await _context.Set<PoliticalLeaderAssignment>()
                .Where(pla => pla.IsActive)
                .Include(pla => pla.User)
                .Include(pla => pla.PoliticalParty)
                .ToListAsync();
        }

        public async Task<PoliticalLeaderAssignment> GetByRelationshipAsync(Guid userId, Guid politicalPartyId)
        {
            return await _context.Set<PoliticalLeaderAssignment>()
                .FirstOrDefaultAsync(pla => 
                            pla.UserId == userId && pla.PoliticalPartyId == politicalPartyId
                );
        }
    }
}
