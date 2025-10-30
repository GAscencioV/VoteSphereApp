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
    internal class ElectionPoliticalPartiesEntityConfiguration : IEntityTypeConfiguration<ElectionPoliticalParties>
    {
        public void Configure(EntityTypeBuilder<ElectionPoliticalParties> builder)
        {
            builder.HasKey(epp => new { epp.ElectionId, epp.PoliticalPartyId });
            builder.ToTable("ElectionPoliticalParties");

            builder.Property(epp => epp.ElectionId).IsRequired();
            builder.Property(epp => epp.PoliticalPartyId).IsRequired();

            builder.HasOne(epp => epp.PoliticalParty)
                .WithMany(pp => pp.Elections)
                .HasForeignKey(epp => epp.PoliticalPartyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(epp => epp.Election)
                .WithMany(e => e.PoliticalParties)
                .HasForeignKey(ep => ep.ElectionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
