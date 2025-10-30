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
    public class CitizenRepository : BaseRepository<Citizen>, ICitizenRepository
    {
        private readonly ApplicationDbContext _context;
        public CitizenRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Citizen> GetByDNIAsync(string dni)
        {
            return await _context.Set<Citizen>().FirstOrDefaultAsync(u => u.DNI == dni);
        }
    }
}
