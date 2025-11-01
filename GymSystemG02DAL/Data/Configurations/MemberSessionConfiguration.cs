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
    internal class MemberSessionConfiguration : IEntityTypeConfiguration<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {
            builder.Property(p => p.CreatedAt).HasColumnName("BookinDate").HasDefaultValueSql("GetDate()");
            builder.Property(p => p.UpdatedAt).IsRequired(false);
            builder.HasKey(p => new { p.SessionId, p.MemberId });
            builder.Ignore(p => p.Id);
        }
    }
}
