using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

internal sealed class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    private const string EnrollmentId = nameof(EnrollmentId);

    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("enrollments");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
        builder.HasOne<StudentProfile>().WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Course>().WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(e => e.Grade, grade =>
        {
            // Lớp chặn cuối ở DB cho khoảng điểm, phòng khi dữ liệu không đi qua Domain.
            grade.ToTable("grades", table =>
                table.HasCheckConstraint(
                    "ck_grades_score_range", FormattableString.Invariant($"score >= {Score.Min} AND score <= {Score.Max}")));
            grade.Property<Guid>(EnrollmentId).HasColumnName("enrollment_id");
            grade.WithOwner().HasForeignKey(EnrollmentId);
            grade.HasKey(EnrollmentId);
            grade.Property(g => g.Score)
                .HasConversion(score => score.Value, value => Score.Create(value).Value)
                .HasPrecision(4, Score.Decimals);
            grade.HasOne<User>().WithMany().HasForeignKey(g => g.RecordedBy).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
