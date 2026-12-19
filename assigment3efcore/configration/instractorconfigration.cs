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
    internal class instractorconfigration : IEntityTypeConfiguration<instractor>
    {
        public void Configure(EntityTypeBuilder<instractor> builder)
        {
            builder.HasKey(i => i.InstructorId);

            builder.Property(i => i.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(i => i.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(i => i.Bio)
                   .IsRequired(false)
                   .HasMaxLength(500);

            builder.Property(i => i.JoinedDate)
                   .IsRequired();
        }
    }
}
