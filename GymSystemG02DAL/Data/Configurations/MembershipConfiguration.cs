using GymSystemG02DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Data.Configurations
{
    internal class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(c => c.CreatedAt).HasColumnName("StartDate").HasDefaultValueSql("GetDate()");
            builder.HasKey(p =>new
            {
                p.PlanId,
                p.MemberId

            });
            builder.Ignore(p => p.Id);
        }
    }
}
