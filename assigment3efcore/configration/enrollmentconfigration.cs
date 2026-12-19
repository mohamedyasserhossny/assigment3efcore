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
    internal class enrollmentconfigration : IEntityTypeConfiguration<enrollement>
    {
        public void Configure(EntityTypeBuilder<enrollement> builder)
        {
            builder.HasKey(e => new { e.studentId, e.courseId });
            builder.Property(e => e.EnrollmentDate)
               .IsRequired();

            builder.Property(e => e.ProgressPercentage)
                   .IsRequired()
                   .HasPrecision(5, 2);

            builder.Property(e => e.Status)
                   .IsRequired();

            builder.Property(e => e.FinalGrade)
                   .IsRequired(false)
                   .HasPrecision(5, 2);
            builder.HasOne(e => e.Student)
               .WithMany(s => s.Enrollments)
               .HasForeignKey(e => e.studentId)
               .IsRequired();

            builder.HasOne(e => e.Course)
                   .WithMany(c => c.Enrollments)
                   .HasForeignKey(e => e.courseId)
                   .IsRequired();
            builder.ToTable(t => t.HasCheckConstraint(
           "CK_Enrollment_ProgressPercentage",
           "[ProgressPercentage] >= 0 AND [ProgressPercentage] <= 100"));

            builder.ToTable(t => t.HasCheckConstraint(
               "CK_Enrollment_FinalGrade",
             "[Status] = 1 OR [FinalGrade] IS NULL"));

        }
    }
}
