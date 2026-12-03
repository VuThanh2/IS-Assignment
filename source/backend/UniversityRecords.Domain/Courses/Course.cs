namespace UniversityRecords.Domain;

/// <summary>Course và phân công Lecturer chỉ đến từ seed data nên không có method tạo / sửa.</summary>
public sealed class Course
{
    public const int CodeMaxLength = 16;
    public const int NameMaxLength = 200;

    private readonly List<CourseAssignment> _assignments = [];

    private Course()
    {
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public IReadOnlyCollection<CourseAssignment> Assignments => _assignments.AsReadOnly();

    public bool IsAssignedTo(Guid lecturerId) => _assignments.Exists(a => a.LecturerId == lecturerId);
}
