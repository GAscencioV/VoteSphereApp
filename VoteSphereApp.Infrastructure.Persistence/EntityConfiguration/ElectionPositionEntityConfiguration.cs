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
    public class ElectionPositionEntityConfiguration : IEntityTypeConfiguration<ElectionPosition>
    {
        public void Configure(EntityTypeBuilder<ElectionPosition> builder)
        {
            builder.HasKey(ep => new { ep.ElectionId, ep.ElectivePositionId });
            builder.ToTable("ElectionPositions");

            builder.Property(ep => ep.ElectionId).IsRequired();
            builder.Property(ep => ep.ElectivePositionId).IsRequired();

            builder.HasOne(ep => ep.ElectivePosition)
                .WithMany(ep => ep.ElectionPositions)
                .HasForeignKey(ep => ep.ElectivePositionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ep => ep.Election)
                .WithMany(e => e.ElectionPositions)
                .HasForeignKey(ep => ep.ElectivePositionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
