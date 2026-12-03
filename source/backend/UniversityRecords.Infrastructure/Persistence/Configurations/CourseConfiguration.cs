using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

internal sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Code).HasMaxLength(Course.CodeMaxLength);
        builder.HasIndex(c => c.Code).IsUnique();
        builder.Property(c => c.Name).HasMaxLength(Course.NameMaxLength);

        builder.OwnsMany(c => c.Assignments, assignments =>
        {
            assignments.ToTable("course_assignments");
            assignments.WithOwner().HasForeignKey(a => a.CourseId);
            assignments.HasKey(a => new { a.CourseId, a.LecturerId });
            assignments.HasOne<User>().WithMany().HasForeignKey(a => a.LecturerId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Navigation(c => c.Assignments).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
