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



#region Q01 - STUDENT SUCCESS OFFICER
//var today = new DateTime(2026, 3, 15);

//// Method Syntax
//var methodSyntaxResult = db.StudentList
//    .Where(student =>
//        student.AdmissionDate.Year == 2025 &&
//        (student.User?.LastLoginAtUtc == null ||
//         student.User.LastLoginAtUtc <= today.AddDays(-30)))
//    .OrderBy(student => student.User?.LastLoginAtUtc)
//    .Select(student => new
//    {
//        StudentNumber = student.StudentNumber,
//        FullName = $"{student.User?.FirstName ?? ""} {student.User?.LastName ?? ""}",
//        LastLoginAtUtc = student.User?.LastLoginAtUtc
//    })
//    .ToList();

//Console.WriteLine("=== Q01 - Method Syntax ===");

//foreach (var student in methodSyntaxResult)
//{
//    Console.WriteLine(
//        $"{student.StudentNumber}  {student.FullName}  last login: {student.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");
//}

//// Query Syntax
//var querySyntaxResult = (
//    from student in db.StudentList
//    where student.AdmissionDate.Year == 2025 &&
//          (student.User?.LastLoginAtUtc == null ||
//           student.User.LastLoginAtUtc <= today.AddDays(-30))
//    orderby student.User?.LastLoginAtUtc
//    select new
//    {
//        StudentNumber = student.StudentNumber,
//        FullName = $"{student.User?.FirstName ?? ""} {student.User?.LastName ?? ""}",
//        LastLoginAtUtc = student.User?.LastLoginAtUtc
//    }
//).ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q01 - Query Syntax ===");

//foreach (var student in querySyntaxResult)
//{
//    Console.WriteLine(
//        $"{student.StudentNumber}  {student.FullName}  last login: {student.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");
//}
#endregion

#region Q02 - COURSE DESIGNER
// Method Syntax

//var firstCs101ModuleMethod = db.CourseList
//    .Where(course => course.Code == "CS101")
//    .SelectMany(course => course.Modules)
//    .OrderBy(module => module.SortOrder)
//    .First();

//var methodSyntaxLessons = firstCs101ModuleMethod.Lessons
//    .OrderBy(lesson => lesson.SortOrder)
//    .Select(lesson => new
//    {
//        LessonOrder = lesson.SortOrder,
//        LessonTitle = lesson.Title,
//        EstimatedMinutes = lesson.EstimatedMinutes
//    })
//    .ToList();

//var methodSyntaxTotalMinutes = methodSyntaxLessons
//    .Sum(lesson => lesson.EstimatedMinutes ?? 0);

//Console.WriteLine("=== Q02 - Method Syntax ===");

//foreach (var lesson in methodSyntaxLessons)
//{
//    Console.WriteLine(
//    $"{lesson.LessonTitle} ({lesson.EstimatedMinutes ?? 0} min)");
//}

//Console.WriteLine($"Total time: {methodSyntaxTotalMinutes} min");


//// Query Syntax

//var firstCs101ModuleQuery = (
//    from course in db.CourseList
//    where course.Code == "CS101"
//    from module in course.Modules
//    orderby module.SortOrder
//    select module
//).First();

//var querySyntaxLessons = (
//    from lesson in firstCs101ModuleQuery.Lessons
//    orderby lesson.SortOrder
//    select new
//    {
//        LessonOrder = lesson.SortOrder,
//        LessonTitle = lesson.Title,
//        EstimatedMinutes = lesson.EstimatedMinutes
//    }
//).ToList();

//var querySyntaxTotalMinutes = querySyntaxLessons
//    .Sum(lesson => lesson.EstimatedMinutes ?? 0);

//Console.WriteLine();
//Console.WriteLine("=== Q02 - Query Syntax ===");

//foreach (var lesson in querySyntaxLessons)
//{
//    Console.WriteLine(
//    $"{lesson.LessonTitle} ({lesson.EstimatedMinutes ?? 0} min)");
//}

//Console.WriteLine($"Total time: {querySyntaxTotalMinutes} min");
#endregion

#region Q03 - Registrar: Empty Sections in 2026-Spring

// Sections in 2026-SPRING with zero enrolled students
//var emptySections = db.SectionList
//    .Where(section =>
//        section.Term.TermCode == "2026-SPRING" &&
//        !section.Enrollments.Any())
//    .Select(section => new
//    {
//        SectionCode = section.SectionCode,
//        CourseName = section.Course.Title,
//        Capacity = section.Capacity
//    })
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q03 - REGISTRAR ===");

//foreach (var section in emptySections)
//{
//    Console.WriteLine(
//        $"{section.SectionCode}  {section.CourseName}  (capacity {section.Capacity})");
//}

#endregion

#region Q04 - HR Manager: Senior Instructors Service Awards

//var seniorInstructors = db.InstructorList
//    .Where(instructor => instructor.Department.Code == "SE")
//    .OrderBy(instructor => instructor.HireDate)
//    .Select(instructor => new
//    {
//        HireDate = instructor.HireDate,
//        FullName = $"{instructor.User.FirstName} {instructor.User.LastName}",
//        AcademicTitle = instructor.AcademicTitle
//    })
//    .Take(5)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q04 - HR MANAGER ===");

//foreach (var instructor in seniorInstructors)
//{
//    Console.WriteLine(
//        $"{instructor.HireDate:yyyy-MM-dd}  {instructor.FullName}, {instructor.AcademicTitle}");
//}

#endregion

#region Q05 - Student App: My Week

//var dayOrder = "SMTWRF";

//var student = db.StudentList
//    .First(student => student.StudentNumber == "S202500108");

//var weeklySchedule = student.Enrollments
//    .Where(enrollment =>
//        enrollment.Section.Term.TermCode == "2026-SPRING" &&
//        enrollment.EnrollmentStatus.Code == "ENROLLED")
//    .SelectMany(enrollment =>
//        enrollment.Section.MeetingSlots.Select(meetingSlot => new
//        {
//            DayCode = meetingSlot.DayCode,
//            StartTime = meetingSlot.StartTime,
//            EndTime = meetingSlot.EndTime,
//            CourseCode = enrollment.Section.Course.Code,
//            CourseTitle = enrollment.Section.Course.Title,
//            Location = enrollment.Section.Location
//        }))
//    .OrderBy(classSchedule => dayOrder.IndexOf(classSchedule.DayCode))
//    .ThenBy(classSchedule => classSchedule.StartTime)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q05 - STUDENT APP ===");

//foreach (var classSchedule in weeklySchedule)
//{
//    Console.WriteLine(
//        $"{classSchedule.DayCode} " +
//        $"{classSchedule.StartTime:HH:mm}-{classSchedule.EndTime:HH:mm}  " +
//        $"{classSchedule.CourseCode} {classSchedule.CourseTitle}  " +
//        $"@ {classSchedule.Location}");
//}

#endregion

#region Q06 - Instructor Dashboard

//var today = new DateTime(2026, 3, 15);

//var instructor = db.InstructorList
//    .First(instructor => instructor.EmployeeNumber == "EMP-2015-1000");

//var instructorSections = instructor.SectionAssignments
//    .Select(assignment => assignment.Section)
//    .Where(section =>
//        section.Term.TermCode == "2026-SPRING" &&
//        section.Term.StartDate <= DateOnly.FromDateTime(today) &&
//        section.Term.EndDate >= DateOnly.FromDateTime(today))
//    .Select(section =>
//    {
//        var enrolledCount = section.Enrollments
//            .Count(enrollment =>
//                enrollment.EnrollmentStatus.CountsTowardCapacity);

//        var waitlistCount = section.Enrollments
//            .Count(enrollment =>
//                enrollment.WaitlistPosition.HasValue);

//        var fillPercentage = section.Capacity == 0
//            ? 0
//            : (int)Math.Round(
//                (double)enrolledCount / section.Capacity * 100);

//        return new
//        {
//            SectionCode = section.SectionCode,
//            EnrolledCount = enrolledCount,
//            Capacity = section.Capacity,
//            FillPercentage = fillPercentage,
//            WaitlistCount = waitlistCount
//        };
//    })
//    .OrderByDescending(section => section.FillPercentage)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q06 - INSTRUCTOR DASHBOARD ===");

//foreach (var section in instructorSections)
//{
//    Console.WriteLine(
//        $"{section.SectionCode}  " +
//        $"{section.EnrolledCount}/{section.Capacity} " +
//        $"({section.FillPercentage}%)  " +
//        $"waitlist {section.WaitlistCount}");
//}

#endregion

#region Q07 - CFO: Payment Methods Report

//var paymentMethodsReport = db.PaymentMethodList
//    .Select(paymentMethod => new
//    {
//        PaymentMethodName = paymentMethod.Name,
//        TotalCollected = paymentMethod.Payments
//            .Sum(payment => payment.Amount),
//        LargestPayment = paymentMethod.Payments.Count == 0
//            ? 0
//            : paymentMethod.Payments.Max(payment => payment.Amount)
//    })
//    .OrderByDescending(paymentMethod => paymentMethod.TotalCollected)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q07 - CFO ===");

//foreach (var paymentMethod in paymentMethodsReport)
//{
//    Console.WriteLine(
//        $"{paymentMethod.PaymentMethodName,-38} " +
//        $"{paymentMethod.TotalCollected:N0} EGP   " +
//        $"largest {paymentMethod.LargestPayment:N0}");
//}

#endregion

#region Q08 - Department Scheduler: Instructors Without Sections

//var instructorsWithoutSections = db.InstructorList
//    .Where(instructor => !instructor.SectionAssignments.Any(
//        assignment => assignment.Section.Term.TermCode == "2026-SPRING"))
//    .Select(instructor => new
//    {
//        DepartmentCode = instructor.Department.Code,
//        InstructorName = instructor.User.FirstName + " " + instructor.User.LastName,
//        AcademicTitle = instructor.AcademicTitle
//    })
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q08 - DEPARTMENT SCHEDULER ===");

//foreach (var instructor in instructorsWithoutSections)
//{
//    Console.WriteLine(
//        $"{instructor.DepartmentCode}  " +
//        $"{instructor.InstructorName} " +
//        $"({instructor.AcademicTitle})");
//}

#endregion

#region Q09 - Search Page: Global Search

//var searchTerm = "Data";

//var courseResults = db.CourseList
//    .Select(course => new
//    {
//        Type = "Course",
//        Code = course.Code,
//        Name = course.Title
//    });

//var programResults = db.ProgramList
//    .Select(program => new
//    {
//        Type = "Program",
//        Code = program.Code,
//        Name = program.Name
//    });

//var departmentResults = db.DepartmentList
//    .Select(department => new
//    {
//        Type = "Department",
//        Code = department.Code,
//        Name = department.Name
//    });

//var searchResults = courseResults
//    .Concat(programResults)
//    .Concat(departmentResults)
//    .Where(result =>
//        result.Code.Contains(searchTerm) ||
//        result.Name.Contains(searchTerm))
//    .ToList();

//var coursesTab = searchResults
//    .Where(result => result.Type == "Course")
//    .ToList();

//Console.WriteLine();
//Console.WriteLine(
//    $"{searchResults.Count} results; Courses tab:");

//foreach (var course in coursesTab)
//{
//    Console.WriteLine($"{course.Code} {course.Name}");
//}

#endregion

#region Q10 - Registrar: Waitlist Promotion

//var sectionsWithNextStudent = db.SectionList
//    .Where(section =>
//        section.Term.TermCode == "2026-SPRING" &&
//        section.Enrollments.Count(enrollment =>
//            enrollment.EnrollmentStatus != null &&
//            enrollment.EnrollmentStatus.CountsTowardCapacity) < section.Capacity)
//    .Select(section => new
//    {
//        SectionCode = section.SectionCode,

//        NextEnrollment = section.Enrollments
//            .Where(enrollment =>
//                enrollment.EnrollmentStatus != null &&
//                enrollment.EnrollmentStatus.Code == "WAITLIST" &&
//                enrollment.WaitlistPosition.HasValue)
//            .OrderBy(enrollment => enrollment.WaitlistPosition)
//            .FirstOrDefault()
//    })
//    .Where(section => section.NextEnrollment != null)
//    .Select(section => new
//    {
//        SectionCode = section.SectionCode,
//        StudentNumber = section.NextEnrollment!.Student == null
//            ? "Unknown"
//            : section.NextEnrollment.Student.StudentNumber,
//        WaitlistPosition = section.NextEnrollment!.WaitlistPosition ?? 0
//    })
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q10 - REGISTRAR ===");

//foreach (var section in sectionsWithNextStudent)
//{
//    Console.WriteLine(
//        $"{section.SectionCode}: promote {section.StudentNumber} " +
//        $"(waitlist #{section.WaitlistPosition})");
//}

#endregion

#region Q11 - Class Roster: Page 2

//var classRoster = db.SectionList
//    .First(section => section.SectionCode == "CS101-T6-S1")
//    .Enrollments
//    .Where(enrollment =>
//        enrollment.EnrollmentStatus.Code == "ENROLLED")
//    .OrderBy(enrollment =>
//        enrollment.Student.User.LastName)
//    .ThenBy(enrollment =>
//        enrollment.Student.User.FirstName)
//    .Skip(10)
//    .Take(10)
//    .Select(enrollment => new
//    {
//        FirstName = enrollment.Student.User.FirstName,
//        LastName = enrollment.Student.User.LastName
//    })
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q11 - CLASS ROSTER ===");

//Console.WriteLine(
//    string.Join(" | ",
//        classRoster.Select(student =>
//            $"{student.LastName}, {student.FirstName}")));

#endregion

#region Q12 - Student Accounts: Invoice Details

//var invoice = db.InvoiceList
//    .First(invoice =>
//        invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

//var invoiceLines = invoice.Items
//    .Select(item => new
//    {
//        Description = item.Description,
//        Amount = item.LineAmount ?? (item.Quantity * item.UnitPrice)
//    })
//    .ToList();

//var totalAmount = invoiceLines
//    .Sum(item => item.Amount);

//var paidAmount = invoice.PaidAmount;

//var remainingAmount = totalAmount - paidAmount;

//Console.WriteLine();
//Console.WriteLine("=== Q12 - STUDENT ACCOUNTS ===");

//foreach (var invoiceLine in invoiceLines)
//{
//    Console.WriteLine(
//        $"{invoiceLine.Description,-40} {invoiceLine.Amount,8:0.##}");
//}

//Console.WriteLine(
//    $"Total {totalAmount:0.##}  " +
//    $"Paid {paidAmount:0.0##}  " +
//    $"Remaining {remainingAmount:0.0##}");

#endregion

#region Q13 - Finance Automation: Unpaid Invoice Email Batches

//var unpaidStudentEmails = db.InvoiceList
//    .Where(invoice =>
//        invoice.PaidAmount < invoice.TotalAmount)
//    .Select(invoice =>
//        invoice.Student.User.Email)
//    .Distinct()
//    .OrderBy(email => email)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q13 - FINANCE AUTOMATION ===");

//for (var batchStart = 0;
//     batchStart < unpaidStudentEmails.Count;
//     batchStart += 100)
//{
//    var emailBatch = unpaidStudentEmails
//        .Skip(batchStart)
//        .Take(100)
//        .ToList();

//    Console.WriteLine(
//        $"batch of {emailBatch.Count}: " +
//        $"{emailBatch[0]} .. " +
//        $"{emailBatch[emailBatch.Count - 1]}");
//}

#endregion

#region Q14 - Academic Advisor: Next Available Courses

//var student = db.StudentList
//    .First(student =>
//        student.StudentNumber == "S202400059");

//var activeMembership = student.Memberships
//    .First(membership => membership.IsActive);

//var studentProgram = activeMembership.Program;

//// Calculate the student's current semester number.
//var admissionSemester = student.AdmissionDate.Month <= 6 ? 0 : 1;

//var currentSemesterNumber =
//    ((2026 - student.AdmissionDate.Year) * 2) +
//    (0 - admissionSemester) + 1;

//// Get passed courses only, without duplicates.
//var passedCourseIds = activeMembership.Enrollments
//    .Where(enrollment =>
//        enrollment.FinalScore.HasValue &&
//        enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore)
//    .Select(enrollment => enrollment.Section.CourseId)
//    .Distinct()
//    .ToList();

//// Get courses available for the student's current academic level.
//var availableCourses = studentProgram.ProgramCourses
//    .Where(programCourse =>
//       programCourse.RecommendedTerm >= currentSemesterNumber && 
//        !passedCourseIds.Contains(programCourse.CourseId) &&
//        programCourse.Course.Prerequisites.All(prerequisite =>
//            passedCourseIds.Contains(prerequisite.PrerequisiteCourseId) &&
//            activeMembership.Enrollments.Any(enrollment =>
//                enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId &&
//                enrollment.FinalScore.HasValue &&
//                enrollment.FinalScore.Value >= prerequisite.MinimumGradePercent)))
//    .Select(programCourse => programCourse.Course.Code)
//    .OrderBy(courseCode => courseCode)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q14 - ACADEMIC ADVISOR ===");

//Console.WriteLine(
//    $"{studentProgram.Code}, passed {passedCourseIds.Count} courses");

//Console.WriteLine(
//    string.Join(", ", availableCourses));

#endregion

#region Q15 - Student Success Officer: Probation Students with Absences

//var probationStudentsWithAbsences = db.StudentList
//    .Where(student =>
//        student.CurrentGpa.HasValue &&
//        student.CurrentGpa.Value < 2.0m)
//    .SelectMany(student => student.Enrollments
//        .Where(enrollment =>
//            enrollment.Section.Term.TermCode == "2026-SPRING" &&
//            enrollment.EnrollmentStatus.Code == "ENROLLED" &&
//            enrollment.AttendanceRecords.Any(attendanceRecord =>
//                attendanceRecord.AttendanceStatus.Code == "ABSENT"))
//        .Select(enrollment => new
//        {
//            StudentNumber = student.StudentNumber,
//            GPA = student.CurrentGpa.Value,
//            CourseCode = enrollment.Section.Course.Code
//        }))
//    .Distinct()
//    .Take(8)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q15 - STUDENT SUCCESS OFFICER ===");

//foreach (var student in probationStudentsWithAbsences)
//{
//    Console.WriteLine(
//        $"{student.StudentNumber} {student.GPA:F2}  {student.CourseCode}");
//}

#endregion

#region Q16 - Dean: Perfect Attendance Award

//var perfectAttendanceAwards = db.SectionList
//    .Where(section =>
//        section.Term.TermCode == "2025-SPRING")
//    .SelectMany(section => section.Enrollments
//        .Where(enrollment =>
//            enrollment.EnrollmentStatus != null &&
//            enrollment.EnrollmentStatus.Code == "ENROLLED" &&
//            section.AttendanceSessions.Count > 0 &&
//            enrollment.AttendanceRecords.Count ==
//                section.AttendanceSessions.Count &&
//            enrollment.AttendanceRecords.All(attendanceRecord =>
//                attendanceRecord.AttendanceStatus != null &&
//                attendanceRecord.AttendanceStatus.CountsAsPresent &&
//                attendanceRecord.AttendanceStatus.Code != "LATE" &&
//                attendanceRecord.MinutesLate == 0))
//        .Select(enrollment => new
//        {
//            StudentNumber = enrollment.Student.StudentNumber,
//            CourseCode = section.Course.Code,
//            SessionCount = section.AttendanceSessions.Count
//        }))
//     .Take(8)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q16 - DEAN ===");

//foreach (var award in perfectAttendanceAwards)
//{
//    Console.WriteLine(
//        $"{award.StudentNumber}  {award.CourseCode}  " +
//        $"({award.SessionCount} sessions)");
//}

#endregion

#region Q17 - Student Success Officer: Students at Risk

//var studentsAtRisk = db.StudentList
//    .Where(student =>
//        student.CurrentGpa.HasValue &&
//        student.CurrentGpa.Value < 2.0m &&
//        student.Enrollments.Any(enrollment =>
//            enrollment.Section.Term.TermCode == "2026-SPRING" &&
//            enrollment.EnrollmentStatus.Code == "ENROLLED"))
//    .Select(student => new
//    {
//        StudentNumber = student.StudentNumber,
//        GPA = student.CurrentGpa!.Value,
//        TotalDebt = student.Invoices
//            .Where(invoice =>
//                invoice.TotalAmount > invoice.PaidAmount)
//            .Sum(invoice =>
//                invoice.TotalAmount - invoice.PaidAmount)
//    })
//    .Where(student => student.TotalDebt > 0)
//    .OrderBy(student => student.GPA)
//    .ThenByDescending(student => student.TotalDebt)
//     .Take(8)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q17 - STUDENT SUCCESS OFFICER ===");

//foreach (var student in studentsAtRisk)
//{
//    Console.WriteLine(
//        $"{student.StudentNumber}  " +
//        $"GPA {student.GPA:F2}  " +
//        $"owes {student.TotalDebt:0.0##}");
//}

#endregion

#region Q18 - Vice President: Hardest Courses

//var hardestCourses = db.SectionList
//    .Where(section =>
//        section.Term != null &&
//        section.Term.TermCode == "2025-SPRING" &&
//        section.Course != null)
//    .SelectMany(section => section.Enrollments
//        .Where(enrollment => enrollment.FinalScore.HasValue)
//        .Select(enrollment => new
//        {
//            CourseId = section.Course.Id,
//            CourseCode = section.Course.Code,
//            FinalScore = enrollment.FinalScore.Value
//        }))
//    .GroupBy(courseResult => new
//    {
//        courseResult.CourseId,
//        courseResult.CourseCode
//    })
//    .Select(courseGroup => new
//    {
//        CourseCode = courseGroup.Key.CourseCode,
//        AverageScore = courseGroup.Average(courseResult => courseResult.FinalScore),
//        MinimumScore = courseGroup.Min(courseResult => courseResult.FinalScore),
//        MaximumScore = courseGroup.Max(courseResult => courseResult.FinalScore)
//    })
//    .OrderBy(course => course.AverageScore)
//    .Take(5)
//    .ToList();

//Console.WriteLine();
//Console.WriteLine("=== Q18 - VICE PRESIDENT ===");

//foreach (var course in hardestCourses)
//{
//    Console.WriteLine(
//        $"{course.CourseCode}  " +
//        $"avg {course.AverageScore:F2}  " +
//        $"min {course.MinimumScore:F2}  " +
//        $"max {course.MaximumScore:F2}");
//}

#endregion

#region Q19 - Student Portal: Transcript

//var transcriptStudent = db.StudentList
//    .FirstOrDefault(student =>
//        student.StudentNumber == "S202300178");

//if (transcriptStudent != null)
//{
//    var transcriptCourses = transcriptStudent.Enrollments
//        .Where(enrollment =>
//                enrollment.FinalGrade != null &&
//                enrollment.Section != null &&
//                enrollment.Section.Term != null &&
//                enrollment.Section.Course != null)
//        .Select(enrollment => new
//        {
//            TermCode = enrollment.Section.Term.TermCode,
//            TermStartDate = enrollment.Section.Term.StartDate,
//            CourseCode = enrollment.Section.Course.Code,
//            FinalGrade = enrollment.FinalGrade,
//            CreditHours = enrollment.Section.Course.CreditHours,
//            IsPassed = enrollment.FinalScore.HasValue &&
//           enrollment.FinalScore.Value >=
//           enrollment.Section.Course.PassingScore
//        })
//        .OrderBy(course => course.TermStartDate)
//        .ThenBy(course => course.CourseCode)
//        .ToList();

//    var displayedTranscript = transcriptCourses
//        .Take(11)
//        .ToList();

//    var totalCreditsEarned = transcriptCourses
//        .Where(course => course.IsPassed)
//        .Sum(course => course.CreditHours);

//    var lastTermStudied = transcriptStudent.Enrollments
//    .Where(enrollment =>
//        enrollment.Section != null &&
//        enrollment.Section.Term != null)
//    .OrderByDescending(enrollment =>
//        enrollment.Section.Term.StartDate)
//    .Select(enrollment =>
//        enrollment.Section.Term.TermCode)
//    .FirstOrDefault();

//    Console.WriteLine();
//    Console.WriteLine("=== Q19 - STUDENT PORTAL ===");

//    foreach (var course in displayedTranscript)
//    {
//        Console.WriteLine(course.TermCode);
//        Console.WriteLine(
//            $"{course.CourseCode}  {course.FinalGrade}  " +
//            $"{course.CreditHours:0.##}h");
//    }

//    Console.WriteLine($"Credits earned: {totalCreditsEarned:0.##}h");
//    Console.WriteLine($"Last term studied: {lastTermStudied ?? "None"}");
//}

#endregion

#region Q20 - Registrar: Courses Needing Extra Sections

var coursesNeedingExtraSections = db.SectionList
    .Where(section =>
        section.Term.TermCode == "2026-SPRING")
    .GroupBy(section => new
    {
        CourseId = section.Course.Id,
        CourseCode = section.Course.Code
    })
    .Where(courseGroup =>
        courseGroup.All(section =>
            section.Enrollments.Count(enrollment =>
                enrollment.EnrollmentStatus != null &&
                enrollment.EnrollmentStatus.CountsTowardCapacity)
            >= section.Capacity * 0.8) &&
        courseGroup.Any(section =>
            section.Enrollments.Any(enrollment =>
                enrollment.EnrollmentStatus != null &&
                enrollment.EnrollmentStatus.Code == "WAITLIST")))
    .Select(courseGroup => new
    {
        CourseCode = courseGroup.Key.CourseCode,
        SectionCount = courseGroup.Count()
    })
    .Take(5)
    .ToList();

Console.WriteLine();
Console.WriteLine("=== Q20 - REGISTRAR ===");

foreach (var course in coursesNeedingExtraSections)
{
    Console.WriteLine(
        $"{course.CourseCode}: {course.SectionCount} sections");
}

#endregion


















