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
    public class CandidateEntityConfiguration : IEntityTypeConfiguration<Candidate>
    {
        public void Configure(EntityTypeBuilder<Candidate> builder)
        {
            builder.HasKey(c => c.Id);
            builder.ToTable("Candidates");

            builder.Property(c => c.Name).IsRequired();
            builder.Property(c => c.LastName).IsRequired();
            builder.Property(c => c.ProfileImage).IsRequired();
            builder.Property(c => c.ElectivePositionId).IsRequired(false);
            builder.Property(c => c.PoliticalPartyId).IsRequired();

            builder.HasOne(c => c.ElectivePosition)
                .WithMany(ep => ep.Candidates)
                .HasForeignKey(c => c.ElectivePositionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.PoliticalParty)
                .WithMany(pp => pp.Candidates)
                .HasForeignKey(c => c.PoliticalPartyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
