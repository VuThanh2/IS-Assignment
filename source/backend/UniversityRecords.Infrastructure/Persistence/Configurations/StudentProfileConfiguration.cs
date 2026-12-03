using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

internal sealed class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.ToTable("student_profiles");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.HasOne<User>().WithOne().HasForeignKey<StudentProfile>(p => p.Id).OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.StudentCode)
            .HasConversion(code => code.Value, value => StudentCode.Create(value).Value)
            .HasMaxLength(StudentCode.Length);
        builder.HasIndex(p => p.StudentCode).IsUnique();

        builder.Property(p => p.FullName).HasMaxLength(StudentProfile.FullNameMaxLength);

        builder.ComplexProperty(p => p.ContactInfo, contact =>
        {
            contact.Property(c => c.Email).HasColumnName("email").HasMaxLength(ContactInfo.EmailMaxLength);
            contact.Property(c => c.Phone).HasColumnName("phone").HasMaxLength(ContactInfo.PhoneMaxLength);
            contact.Property(c => c.Address).HasColumnName("address").HasMaxLength(ContactInfo.AddressMaxLength);
        });
    }
}
