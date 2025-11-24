using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.Entities;

namespace TutoriumBD.Data.Context
{
    public class TutoriumDbContext : DbContext
    {
        public TutoriumDbContext(DbContextOptions<TutoriumDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<TutorProfile> TutorProfiles { get; set; }

        // Add more DbSets as needed

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TutoriumDbContext).Assembly);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<TutorProfile>()
                .HasOne(t => t.User)
                .WithOne()
                .HasForeignKey<TutorProfile>(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TutorProfile>()
                .HasIndex(t => t.UserId)
                .IsUnique();
        }
    }
}
