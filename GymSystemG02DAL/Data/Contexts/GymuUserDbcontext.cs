using GymSystemG02DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Data.Contexts
{
    public class GymuUserDbcontext :IdentityDbContext<ApplicationUser>
    {
        public GymuUserDbcontext(DbContextOptions<GymuUserDbcontext> options): base(options) 
        {

        }   
      
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<ApplicationUser>(All =>
            {
                All.Property(p => p.FirstName)
                               .HasColumnType("varchar")
                                .HasMaxLength(50);
                All.Property(p => p.LastName)
                                .HasColumnType("varchar")
                                .HasMaxLength(50);


            });
        }
        //public DbSet<ApplicationUser> Users{ get; set; }
        //public DbSet<IdentityRole> Roles{ get; set; }
        //public DbSet<IdentityUserRole<string>> UserRoles{ get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<MemberSession> MemberSessions { get; set; }
        
    }
}
