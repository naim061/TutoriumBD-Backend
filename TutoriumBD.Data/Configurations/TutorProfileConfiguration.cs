using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.Entities;

namespace TutoriumBD.Data.Configurations
{
    public class TutorProfileConfiguration : IEntityTypeConfiguration<TutorProfile>
    {
        public void Configure(EntityTypeBuilder<TutorProfile> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Bio)
                   .IsRequired();

            builder.Property(t => t.ExperienceYears)
                   .IsRequired();

            builder.Property(t => t.Subjects)
                   .IsRequired();

            builder.Property(t => t.Location)
                   .HasMaxLength(256)
                   .IsRequired();

            builder.Property(t => t.University)
                   .HasMaxLength(256)
                   .IsRequired();


            builder.Property(t => t.ProfilePicturePath)
                   .HasMaxLength(500);

            builder.Property(t => t.NIDPicturePath)
                   .HasMaxLength(500);

            // Relationship with User
            builder.HasOne(t => t.User)
                   .WithMany()
                   .HasForeignKey(t => t.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
