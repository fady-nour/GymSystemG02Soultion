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
    internal class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(p =>
            {
                p.HasCheckConstraint("SessionCapacityCheckVAlid", "Capacity between 1 and 25");
                p.HasCheckConstraint("SessionEnddDteCheckVAlid", "EndDate > StartDate");

            });
            #region 1:m SessionCategory
            builder.HasOne(p=>p.SessionCategory).WithMany(p => p.Sessions).HasForeignKey(p=>p.CategoryId);
            #endregion
            #region 1:m SessionTrainer
            builder.HasOne(p=>p.SessionTrainer).WithMany(p=>p.TrainerSessions).HasForeignKey(p=>p.TrainerId);
            #endregion
        }
    }
}
