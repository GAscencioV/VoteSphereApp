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
    public class PoliticalAllianceRequestEntityConfiguration : IEntityTypeConfiguration<PoliticalAllianceRequest>
    {
        public void Configure(EntityTypeBuilder<PoliticalAllianceRequest> builder)
        {
            builder.HasKey(par => new { par.RequesterId, par.RequestedId });
            builder.ToTable("PoliticalAllianceRequests");

            builder.Property(par => par.RequesterId).IsRequired();
            builder.Property(par => par.RequestedId).IsRequired();

            builder.HasOne(par => par.Requester)
                .WithMany(pp => pp.PoliticalAllianceRequestsSent)
                .HasForeignKey(par => par.RequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(par => par.Requested)
                .WithMany(pp => pp.PoliticalAllianceRequestsReceived)
                .HasForeignKey(par => par.RequestedId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
