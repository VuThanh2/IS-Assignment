namespace UniversityRecords.Domain;

public sealed class CourseAssignment
{
    private CourseAssignment()
    {
    }

    public Guid CourseId { get; private set; }

    public Guid LecturerId { get; private set; }
}
