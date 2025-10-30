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
    public class ElectivePositionRepository : BaseRepository<ElectivePosition>, IElectivePositionRepository
    {
        private readonly ApplicationDbContext _context;

        public ElectivePositionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<ICollection<ElectivePosition>> GetAllActiveAsync()
        {
            return await _context.Set<ElectivePosition>()
                .Where(pp => pp.IsActive)
                .Include(pp => pp.Candidates)
                .ToListAsync();
        }
    }
}
