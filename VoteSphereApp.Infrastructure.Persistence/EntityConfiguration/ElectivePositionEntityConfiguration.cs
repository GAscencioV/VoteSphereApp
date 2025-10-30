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
    public class ElectivePositionEntityConfiguration : IEntityTypeConfiguration<ElectivePosition>
    {
        public void Configure(EntityTypeBuilder<ElectivePosition> builder)
        {
            builder.HasKey(ep => ep.Id);
            builder.ToTable("ElectivePositions");

            builder.Property(ep => ep.Name).IsRequired();
            builder.Property(ep => ep.Description).IsRequired();


        }
    }
}
