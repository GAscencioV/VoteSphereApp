using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;
namespace VoteSphereApp.Infrastructure.Persistence.EntityConfiguration
{
    public class VoteEntityConfiguration : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> builder)
        {
            builder.HasKey(v => v.Id);
            builder.ToTable("Votes");

            builder.Property(v => v.CitizenId).IsRequired();
            builder.Property(v => v.ElectionId).IsRequired();
        }
    }
}
