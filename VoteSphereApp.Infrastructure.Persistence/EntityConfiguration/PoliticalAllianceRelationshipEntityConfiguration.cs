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
    public class PoliticalAllianceRelationshipEntityConfiguration : IEntityTypeConfiguration<PoliticalAllianceRelationship>
    {
        public void Configure(EntityTypeBuilder<PoliticalAllianceRelationship> builder)
        {
            builder.HasKey(par => par.Id);
            builder.ToTable("PoliticalAllianceRelationship");

            builder.Property(par => par.InvitedPoliticalPartyId).IsRequired();
            builder.Property(par => par.MainPoliticalPartyId).IsRequired();

            builder.HasOne(par => par.MainPoliticalParty)
                .WithMany(pp => pp.PoliticalAllianceRelationships)
                .HasForeignKey(par => par.MainPoliticalPartyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(par => par.InvitedPoliticalParty)
                .WithMany(pp => pp.PoliticalAllianceRelationshipsAccepted)
                .HasForeignKey(par => par.InvitedPoliticalPartyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
