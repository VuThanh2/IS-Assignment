namespace UniversityRecords.Tests;

/// <summary>Id cố định trong database/seed-data.sql (Test Plan, mục 2).</summary>
public static class SeedData
{
    public const string Password = "Demo@2026";

    public static readonly Guid Admin1 = Guid.Parse("10000000-0000-4000-8000-000000000001");
    public static readonly Guid Auditor1 = Guid.Parse("10000000-0000-4000-8000-000000000002");
    public static readonly Guid LectStudent = Guid.Parse("10000000-0000-4000-8000-000000000006");
    public static readonly Guid Student1 = Guid.Parse("10000000-0000-4000-8000-000000000007");
    public static readonly Guid Student2 = Guid.Parse("10000000-0000-4000-8000-000000000008");

    /// <summary>Môn A (502045): lecturer1, lectstudent. Môn B (503040): lecturer2.</summary>
    public static readonly Guid CourseA = Guid.Parse("20000000-0000-4000-8000-000000000001");
    public static readonly Guid CourseB = Guid.Parse("20000000-0000-4000-8000-000000000002");

    /// <summary>student1 – môn A, đã có điểm 7.50.</summary>
    public static readonly Guid Student1CourseA = Guid.Parse("30000000-0000-4000-8000-000000000001");

    /// <summary>student2 – môn B, chưa có điểm.</summary>
    public static readonly Guid Student2CourseB = Guid.Parse("30000000-0000-4000-8000-000000000002");

    /// <summary>lectstudent – môn A, chưa có điểm.</summary>
    public static readonly Guid LectStudentCourseA = Guid.Parse("30000000-0000-4000-8000-000000000003");

    public const decimal Student1CourseAScore = 7.50m;
}
