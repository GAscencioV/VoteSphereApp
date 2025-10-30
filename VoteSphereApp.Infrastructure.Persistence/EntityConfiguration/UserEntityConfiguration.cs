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
    public class UserEntityConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.ToTable("Users");

            builder.Property(u => u.Name).IsRequired();
            builder.Property(u => u.Password).IsRequired();
            builder.Property(u => u.Email).IsRequired();
            builder.Property(u => u.Role).IsRequired();
            builder.Property(u => u.LastName).IsRequired();
            builder.Property(u => u.UserName).IsRequired().HasConversion(v => v.ToLowerInvariant(), v => v);
            builder.Property(u => u.PoliticalPartyId).IsRequired(false);

            builder.HasOne(u => u.PoliticalParty)
                .WithMany(pp => pp.Users)
                .HasForeignKey(u => u.PoliticalPartyId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
