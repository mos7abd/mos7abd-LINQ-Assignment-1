using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


// gpa > 2


// selectMany => allow projection
// source => studentProfile
// target => ernrollments

var names = db.DepartmentList
    .Where(d => d.Code == "CS")
    .SelectMany(d => d.Courses)
    .SelectMany(c => c.Sections)
    .Where(s => s.Term.TermCode == "2026-SPRING")
    .SelectMany(s => s.Instructors)
    .Select(t => t.Instructor.User.FirstName)
    .Distinct();



// Q01 - STUDENT SUCCESS OFFICER

var today = new DateTime(2026, 3, 15);

// Method Syntax
var methodSyntaxResult = db.StudentList
    .Where(student =>
        student.AdmissionDate.Year == 2025 &&
        (student.User?.LastLoginAtUtc == null ||
         student.User.LastLoginAtUtc <= today.AddDays(-30)))
    .OrderBy(student => student.User?.LastLoginAtUtc)
    .Select(student => new
    {
        StudentNumber = student.StudentNumber,
        FullName = $"{student.User?.FirstName ?? ""} {student.User?.LastName ?? ""}",
        LastLoginAtUtc = student.User?.LastLoginAtUtc
    })
    .ToList();

Console.WriteLine("=== Q01 - Method Syntax ===");

foreach (var student in methodSyntaxResult)
{
    Console.WriteLine(
        $"{student.StudentNumber}  {student.FullName}  last login: {student.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");
}

// Query Syntax
var querySyntaxResult = (
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025 &&
          (student.User?.LastLoginAtUtc == null ||
           student.User.LastLoginAtUtc <= today.AddDays(-30))
    orderby student.User?.LastLoginAtUtc
    select new
    {
        StudentNumber = student.StudentNumber,
        FullName = $"{student.User?.FirstName ?? ""} {student.User?.LastName ?? ""}",
        LastLoginAtUtc = student.User?.LastLoginAtUtc
    }
).ToList();

Console.WriteLine();
Console.WriteLine("=== Q01 - Query Syntax ===");

foreach (var student in querySyntaxResult)
{
    Console.WriteLine(
        $"{student.StudentNumber}  {student.FullName}  last login: {student.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");
}
