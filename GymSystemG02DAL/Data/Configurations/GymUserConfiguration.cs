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
    internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(p => p.Name).
                HasColumnType("varchar").
                HasMaxLength(50); 
            builder.Property(p => p.Email).
                HasColumnType("varchar").
                HasMaxLength(100); 
            builder.Property(p => p.Phone).
                HasColumnType("varchar").
                HasMaxLength(11);
            builder.ToTable(a => {
                a.HasCheckConstraint("GymUserValidEmailCheck", "Email LIKE '%@%.%'");
                a.HasCheckConstraint("GymUserValidPhoneCheck", "Phone LIKE '01%' AND Phone NOT LIKE '%[^0-9]%'");
                }

            );
            builder.HasIndex(p => p.Email).IsUnique();
            builder.HasIndex(p => p.Phone).IsUnique();

            builder.OwnsOne(p => p.Address, o =>
            {
                o.Property(p => p.Street).
                HasColumnName("Street").
                HasColumnType("varchar").HasMaxLength(30);
                o.Property(p => p.City).
                HasColumnName("City").
                HasColumnType("varchar").HasMaxLength(30);
            });
        }
    }
}
