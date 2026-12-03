namespace UniversityRecords.Domain;

public sealed record Score
{
    public const decimal Min = 0m;
    public const decimal Max = 10m;
    public const int Decimals = 2;

    private Score(decimal value) => Value = value;

    public decimal Value { get; }

    public static Result<Score> Create(decimal value) =>
        value is >= Min and <= Max && decimal.Round(value, Decimals) == value
            ? new Score(value)
            : EnrollmentErrors.InvalidScore;
}
