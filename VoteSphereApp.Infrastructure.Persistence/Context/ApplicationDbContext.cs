using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Commons;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){}

        DbSet<Candidate> Candidates { get; set; } 
        DbSet<Citizen> Citizens { get; set; } 
        DbSet<Election> Elections { get; set; } 
        DbSet<ElectionPosition> ElectionPositions { get; set; } 
        DbSet<ElectivePosition> ElectivePositions { get; set; } 
        DbSet<ElectivePositionAssignment> ElectivePositionAssignments { get; set; } 
        DbSet<PoliticalAllianceRelationship> PoliticalAllianceRelationships { get; set; } 
        DbSet<PoliticalAllianceRequest> PoliticalAllianceRequests { get; set; } 
        DbSet<PoliticalLeaderAssignment> PoliticalLeaderAssignments { get; set; }
        DbSet<PoliticalParty> PoliticalParties { get; set; } 
        DbSet<User> Users { get; set; }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<AuditableBaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.Now;
                        entry.Entity.CreatedBy = "system";
                        entry.Entity.IsActive = true;
                        break;

                    case EntityState.Modified:
                        entry.Entity.ModifiedAt = DateTime.Now;
                        entry.Entity.ModifiedBy = "system";
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
