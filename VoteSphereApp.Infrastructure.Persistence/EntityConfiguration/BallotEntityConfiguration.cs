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
    public class BallotEntityConfiguration : IEntityTypeConfiguration<Ballot>
    {
        public void Configure(EntityTypeBuilder<Ballot> builder)
        {
            builder.HasKey(b => b.Id);
            builder.ToTable("Ballots");

            builder.Property(c => c.CandidateId).IsRequired(false);
            builder.Property(c => c.ElectivePositionId).IsRequired(false);
            builder.Property(c => c.PoliticalPartyId).IsRequired(false);

            builder.HasOne(c => c.PoliticalParty)
                .WithMany(pp => pp.Ballots)
                .HasForeignKey(c => c.PoliticalPartyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.ElectivePosition)
                .WithMany(ep => ep.Ballots)
                .HasForeignKey(c => c.ElectivePositionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Candidate)
                .WithMany(c => c.Ballots)
                .HasForeignKey(c => c.CandidateId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.votes)
                .WithMany(v => v.Ballots)
                .UsingEntity(j => j.ToTable("VoteBallots"));
        }
    }
}
