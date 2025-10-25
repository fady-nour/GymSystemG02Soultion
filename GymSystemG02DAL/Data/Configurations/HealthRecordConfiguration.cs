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
    internal class HealthRecordConfiguration : IEntityTypeConfiguration<HealthRecord>
    {
        public void Configure(EntityTypeBuilder<HealthRecord> builder)
        {
            builder.ToTable("Members");
            builder.HasOne<Member>().WithOne(x=>x.HealthRecord).HasForeignKey<HealthRecord>(p=>p.Id);
            builder.Ignore(p=>p.CreatedAt);
            builder.Ignore(p=>p.UpdatedAt);
            builder.Property(e => e.Hight).HasPrecision(10, 2);
            builder.Property(e => e.Weight).HasPrecision(10, 2);
        }
    }
}
