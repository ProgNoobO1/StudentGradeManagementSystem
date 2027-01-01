using Bogus;

namespace StudentGradeManagementSystem.Components.Models;

public sealed class DashboardMockData
{
    private const int Seed = 2032026;

    public IReadOnlyList<StudentRecord> TopStudents { get; }
    public IReadOnlyList<StudentRecord> SupportStudents { get; }
    public IReadOnlyList<GradeCount> GradeCounts { get; }
    public IReadOnlyList<SubjectStatistic> SubjectStatistics { get; }

    public DashboardMockData()
    {
        Randomizer.Seed = new Random(Seed);

        TopStudents = GenerateStudents(3, 85, 96);
        SupportStudents = GenerateStudents(3, 28, 44);
        GradeCounts = GenerateGradeCounts();
        SubjectStatistics = GenerateSubjectStatistics();
    }

    private static IReadOnlyList<StudentRecord> GenerateStudents(
        int count,
        int minimumScore,
        int maximumScore)
    {
        var studentIds = 1000;

        return new Faker<StudentRecord>()
            .CustomInstantiator(faker =>
            {
                var score = faker.Random.Int(minimumScore, maximumScore);
                var studentId = $"STU-{studentIds++}";

                return new StudentRecord(
                    studentId,
                    faker.Name.FullName(),
                    faker.PickRandom("CS-201", "CS-202", "CS-203"),
                    score,
                    GetGrade(score));
            })
            .Generate(count);
    }

    private static IReadOnlyList<GradeCount> GenerateGradeCounts()
    {
        return
        [
            new("A", 18, "grade-a"),
            new("A-", 24, "grade-a"),
            new("B", 38, "grade-b"),
            new("C", 26, "grade-c"),
            new("D", 8, "grade-d"),
            new("F", 6, "grade-f")
        ];
    }

    private static IReadOnlyList<SubjectStatistic> GenerateSubjectStatistics()
    {
        var subjects = new[]
        {
            "CS-201 · Databases",
            "CS-203 · Networking",
            "CS-202 · Algorithms"
        };

        return new Faker<SubjectStatistic>()
            .CustomInstantiator(faker => new SubjectStatistic(
                subjects[faker.IndexFaker],
                faker.Random.Int(60, 82),
                faker.Random.Int(90, 118)))
            .Generate(subjects.Length);
    }

    private static string GetGrade(int score)
    {
        return score switch
        {
            >= 90 => "A",
            >= 85 => "A-",
            >= 80 => "B+",
            >= 70 => "B",
            >= 60 => "C",
            >= 45 => "D",
            _ => "F"
        };
    }
}

public sealed record GradeCount(string Grade, int Count, string Style);

public sealed record SubjectStatistic(string Name, int Average, int Passed);
