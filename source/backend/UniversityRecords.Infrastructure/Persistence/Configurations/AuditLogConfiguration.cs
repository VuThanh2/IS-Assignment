using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

/// <summary>Append-only còn được ép ở DB: <c>app_user</c> chỉ có INSERT / SELECT trên bảng này (xem schema.sql).</summary>
internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).UseIdentityAlwaysColumn();

        builder.Property(l => l.ActorUsername).HasMaxLength(AuditLog.ActorUsernameMaxLength);
        builder.Property(l => l.EventType).HasConversion<string>().HasMaxLength(64);
        builder.Property(l => l.TargetType).HasMaxLength(AuditLog.TargetTypeMaxLength);
        builder.Property(l => l.TargetId).HasMaxLength(AuditLog.TargetIdMaxLength);
        builder.Property(l => l.Result).HasConversion<string>().HasMaxLength(16);
        builder.Property(l => l.Details).HasMaxLength(AuditLog.DetailsMaxLength);

        builder.HasIndex(l => l.Timestamp);
        builder.HasIndex(l => new { l.EventType, l.Timestamp });
    }
}
