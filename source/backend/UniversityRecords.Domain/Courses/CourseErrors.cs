namespace UniversityRecords.Domain;

public static class CourseErrors
{
    public static readonly Error NotFound = Error.NotFound("Course.NotFound", "Course was not found.");

    public static readonly Error NotAssigned = Error.Forbidden(
        "Course.NotAssigned", "You are not assigned to this course.");
}
