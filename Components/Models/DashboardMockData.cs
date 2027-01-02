using Bogus;

namespace StudentGradeManagementSystem.Components.Models;

public sealed class DashboardMockData
{
    private const int Seed = 20270102;
    private static readonly string[] SubjectNames =
    [
        "CS-201 · Databases",
        "CS-203 · Networking",
        "CS-202 · Algorithms"
    ];

    public IReadOnlyList<StudentRecord> TopStudents { get; }
    public IReadOnlyList<StudentRecord> SupportStudents { get; }
    public IReadOnlyList<StudentRecord> Students { get; }
    public IReadOnlyList<GradeCount> GradeCounts { get; }
    public IReadOnlyList<SubjectStatistic> SubjectStatistics { get; }
    public DashboardSummary Summary { get; }
    public IReadOnlyList<SemesterAverage> SemesterTrend { get; }

    public DashboardMockData()
    {
        Randomizer.Seed = new Random(Seed);

        Students = GenerateStudents(120);
        TopStudents = Students.OrderByDescending(student => student.Score).Take(3).ToArray();
        SupportStudents = Students.OrderBy(student => student.Score).Take(3).ToArray();
        GradeCounts = GenerateGradeCounts(Students);
        SubjectStatistics = GenerateSubjectStatistics(Students);
        Summary = GenerateSummary(Students, GradeCounts);
        SemesterTrend = GenerateSemesterTrend(Summary.ClassAverage);
    }

    private static IReadOnlyList<StudentRecord> GenerateStudents(int count)
    {
        var studentIds = 1000;

        return new Faker<StudentRecord>()
            .CustomInstantiator(faker =>
            {
                var score = faker.Random.Int(28, 96);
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

    private static IReadOnlyList<GradeCount> GenerateGradeCounts(IReadOnlyList<StudentRecord> students)
    {
        var grades = new[] { "A", "A-", "B", "C", "D", "F" };
        var styles = new[] { "grade-a", "grade-a", "grade-b", "grade-c", "grade-d", "grade-f" };

        return grades.Select((grade, index) => new GradeCount(
            grade,
            students.Count(student => GetGrade(student.Score) == grade),
            styles[index])).ToArray();
    }

    private static IReadOnlyList<SubjectStatistic> GenerateSubjectStatistics(
        IReadOnlyList<StudentRecord> students)
    {
        return SubjectNames.Select(subjectName =>
        {
            var subjectCode = subjectName[..6];
            var subjectStudents = students.Where(student => student.Subject == subjectCode).ToArray();
            var average = subjectStudents.Length == 0
                ? 0
                : (int)Math.Round(subjectStudents.Average(student => student.Score));

            return new SubjectStatistic(
                subjectName,
                average,
                subjectStudents.Count(student => student.Score >= 45));
        }).ToArray();
    }

    private static DashboardSummary GenerateSummary(
        IReadOnlyList<StudentRecord> students,
        IReadOnlyList<GradeCount> gradeCounts)
    {
        var mostCommonGrade = gradeCounts.OrderByDescending(grade => grade.Count).First();
        var classAverage = (int)Math.Round(students.Average(student => student.Score));
        var passCount = students.Count(student => student.Score >= 45);
        var failCount = students.Count - passCount;
        var highestScore = students.Max(student => student.Score);
        var lowestScore = students.Min(student => student.Score);

        return new DashboardSummary(
            classAverage,
            mostCommonGrade.Grade,
            highestScore,
            lowestScore,
            passCount,
            failCount,
            (int)Math.Round(passCount * 100d / students.Count),
            failCount);
    }

    private static IReadOnlyList<SemesterAverage> GenerateSemesterTrend(int currentAverage)
    {
        var faker = new Faker();
        var semesterOne = Math.Max(40, currentAverage - faker.Random.Int(7, 12));
        var semesterTwo = Math.Min(currentAverage, semesterOne + faker.Random.Int(2, 4));
        var semesterThree = Math.Min(currentAverage, semesterTwo + faker.Random.Int(1, 3));

        return
        [
            new("S1", semesterOne),
            new("S2", semesterTwo),
            new("S3", semesterThree),
            new("S4*", currentAverage)
        ];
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

public sealed record DashboardSummary(
    int ClassAverage,
    string MostCommonGrade,
    int HighestScore,
    int LowestScore,
    int PassCount,
    int FailCount,
    int PassRate,
    int StudentsNeedingSupport);

public sealed record SemesterAverage(string Semester, int Average);
