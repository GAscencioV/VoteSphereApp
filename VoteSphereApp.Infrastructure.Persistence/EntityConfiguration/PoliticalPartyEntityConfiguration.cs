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
    public class PoliticalPartyEntityConfiguration : IEntityTypeConfiguration<PoliticalParty>
    {
        public void Configure(EntityTypeBuilder<PoliticalParty> builder)
        {
            builder.HasKey(pp => pp.Id);
            builder.ToTable("PoliticalParties");

            builder.Property(pp => pp.Name).IsRequired();
            builder.Property(pp => pp.Acronym).IsRequired().HasConversion(v => v.ToUpperInvariant(), v => v);
            builder.Property(pp => pp.Description).IsRequired(false);
            builder.Property(pp => pp.Logo).IsRequired();
        }
    }
}
