using EF3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF3.Data.Configuratios
{
    public class EnrollmentConfig : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => new { e.StudentId, e.CourseId });
            builder.Property(e => e.EnrollmentDate)
                .IsRequired();
            builder.Property(e => e.ProgressPercentage)
                .IsRequired()
                .HasPrecision(5, 2);
            builder.Property(e => e.Status)
                .IsRequired()
                .HasConversion<int>();
            builder.Property(e => e.FinalGrade)
            .IsRequired(false)
            .HasPrecision(5, 2);

            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

        }
    }


}
