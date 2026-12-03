namespace UniversityRecords.Domain;

public static class EnrollmentErrors
{
    public static readonly Error InvalidScore = Error.Validation(
        "Enrollment.InvalidScore", "Score must be between 0 and 10 with at most 2 decimal places.");

    public static readonly Error NotFound = Error.NotFound("Enrollment.NotFound", "Enrollment was not found.");

    public static readonly Error AlreadyEnrolled = Error.Conflict(
        "Enrollment.AlreadyEnrolled", "The student is already enrolled in this course.");

    public static readonly Error AlreadyGraded = Error.Conflict(
        "Enrollment.AlreadyGraded", "An enrollment that already has a grade cannot be removed.");

    public static readonly Error CannotGradeOwnEnrollment = Error.Forbidden(
        "Enrollment.CannotGradeOwnEnrollment", "You cannot grade your own enrollment.");
}
