using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Infrastructure.Persistence.EntityConfiguration
{
    public class PoliticalLeaderAssignmentEntityConfiguration : IEntityTypeConfiguration<PoliticalLeaderAssignment>
    {
        public void Configure(EntityTypeBuilder<PoliticalLeaderAssignment> builder)
        {
            builder.HasKey(pla => pla.Id);
            builder.ToTable("PoliticalLeaderAssignments");

            builder.Property(pla => pla.UserId).IsRequired();
            builder.Property(pla => pla.PoliticalPartyId).IsRequired();

            builder.HasOne(pla => pla.User)
                .WithMany(u => u.PoliticalLeaderAssignments)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pla => pla.PoliticalParty)
                .WithMany(pp => pp.PoliticalLeaderAssignments)
                .HasForeignKey(u => u.PoliticalPartyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
