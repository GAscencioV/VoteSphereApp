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
    public class CandidateRepository : BaseRepository<Candidate>, ICandidateRepository
    {
        private readonly ApplicationDbContext _context;

        public CandidateRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<Candidate>> GetAllActiveWithoutPositionAsync()
        {
            return await _context.Set<Candidate>().Where(c => c.IsActive && c.ElectivePosition == null)
                .ToListAsync();
        }

        public async Task<ICollection<Candidate>> GetAllActiveWithPositionAsync()
        {
            return await _context.Set<Candidate>().Where(c => c.IsActive && c.ElectivePositionId != null)
                .Include(c => c.ElectivePosition)
                .ToListAsync();
        }

        public async Task<ICollection<Candidate>> GetAllByPoliticalPartyId(string id)
        {
            return await _context.Set<Candidate>().Where(c => c.PoliticalPartyId.ToString() == id)
                .Include(c => c.ElectivePosition)
                .ToListAsync();
        }
    }
}
