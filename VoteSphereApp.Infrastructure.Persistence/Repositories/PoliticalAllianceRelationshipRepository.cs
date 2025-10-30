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
    public class PoliticalAllianceRelationshipRepository : BaseRepository<PoliticalAllianceRelationship>, IPoliticalAllianceRelationshipRepository
    {
        private readonly ApplicationDbContext _context;

        public PoliticalAllianceRelationshipRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<PoliticalAllianceRelationship>> GetAllRelatedToId(string id)
        {
            return await _context.Set<PoliticalAllianceRelationship>()
                .Where(pra => pra.MainPoliticalPartyId.ToString() == id || pra.InvitedPoliticalPartyId.ToString() == id)
                .Include(pra => pra.MainPoliticalParty)
                .Include(pra => pra.InvitedPoliticalParty)
                .ToListAsync();
        }
    }
}
