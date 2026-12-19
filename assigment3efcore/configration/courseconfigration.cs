using assigment3efcore.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment3efcore.configration
{
    internal class courseconfigration : IEntityTypeConfiguration<course>
    {
        public void Configure(EntityTypeBuilder<course> builder)
        {
            builder.HasKey(c => c.CourseId);

            builder.Property(c => c.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Description)
                   .IsRequired(false)
                   .HasMaxLength(1000);

            builder.Property(c => c.Price)
                   .IsRequired()
                   .HasPrecision(10, 2);

            builder.Property(c => c.Level)
                   .IsRequired();

            builder.Property(c => c.IsPublished)
                   .IsRequired();

            builder.Property(c => c.PublishedDate)
                   .IsRequired(false);
            builder.HasOne(c => c.instractor).WithMany(c => c.courses).HasForeignKey(c => c.instractorid).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(c => c.Category)
       .WithMany(c => c.Courses)
       .HasForeignKey(c => c.catogryid)
       .IsRequired();




        }
    }
}
