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
    public class ElectivePositionAssignmentEntityConfiguration : IEntityTypeConfiguration<ElectivePositionAssignment>
    {
        public void Configure(EntityTypeBuilder<ElectivePositionAssignment> builder)
        {
            builder.HasKey(epa => epa.Id);
            builder.ToTable("ElectivePositionAssignments");

            builder.Property(epa => epa.CandidateId).IsRequired();
            builder.Property(epa => epa.ElectivePositionId).IsRequired();

            builder.HasOne(epa => epa.Candidate)
                .WithMany(c => c.ElectivePositionAssignments)
                .HasForeignKey(epa => epa.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(epa => epa.ElectivePosition)
                .WithMany(ep => ep.ElectivePositionAssignments)
                .HasForeignKey(epa => epa.ElectivePositionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
