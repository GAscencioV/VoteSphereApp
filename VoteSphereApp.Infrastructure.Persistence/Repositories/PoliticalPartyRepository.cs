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
    public class PoliticalPartyRepository : BaseRepository<PoliticalParty>, IPoliticalPartyRepository
    {
        private readonly ApplicationDbContext _context;

        public PoliticalPartyRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PoliticalParty> GetByAcronymAsync(string acronym)
        {
            return await _context.Set<PoliticalParty>().FirstOrDefaultAsync(e => e.Acronym.ToUpper() == acronym.ToUpper());
        }
        public override async Task<ICollection<PoliticalParty>> GetAllActiveAsync()
        {
            return await _context.Set<PoliticalParty>()
                .Where(pp => pp.IsActive)
                .Include(pp => pp.Candidates)
                .ThenInclude(c => c.ElectivePosition)
                .ToListAsync();
        }
    }
}
