namespace UniversityRecords.Domain;

public static class StudentErrors
{
    public static readonly Error InvalidStudentCode = Error.Validation(
        "Student.InvalidStudentCode", "Student code must be 8 letters or digits.");

    public static readonly Error InvalidFullName = Error.Validation(
        "Student.InvalidFullName", $"Full name is required and must be at most {StudentProfile.FullNameMaxLength} characters.");

    public static readonly Error InvalidEmail = Error.Validation("Student.InvalidEmail", "Email is not valid.");

    public static readonly Error InvalidPhone = Error.Validation(
        "Student.InvalidPhone", "Phone must be 9-15 digits, optionally starting with '+'.");

    public static readonly Error InvalidAddress = Error.Validation(
        "Student.InvalidAddress", $"Address must be at most {ContactInfo.AddressMaxLength} characters.");

    public static readonly Error NotFound = Error.NotFound("Student.NotFound", "Student profile was not found.");

    public static readonly Error AccountNotStudent = Error.Conflict(
        "Student.AccountNotStudent", "The account does not have the Student role.");

    public static readonly Error ProfileAlreadyExists = Error.Conflict(
        "Student.ProfileAlreadyExists", "The account already has a student profile.");

    public static readonly Error StudentCodeTaken = Error.Conflict(
        "Student.StudentCodeTaken", "Student code is already in use.");
}
