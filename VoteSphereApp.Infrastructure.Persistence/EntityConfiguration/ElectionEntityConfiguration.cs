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
    public class ElectionEntityConfiguration : IEntityTypeConfiguration<Election>
    {
        public void Configure(EntityTypeBuilder<Election> builder)
        {
            builder.HasKey(e => e.Id);
            builder.ToTable("Elections");

            builder.Property(e => e.Name).IsRequired();
            builder.Property(e => e.Date).IsRequired();
        }
    }
}
