using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Context
{
    public static class SeedData
    {
        public static readonly Semester[] Semesters =
        [
            new() { SemesterId = 1, SemesterName = "Spring 2025", StartDate = new DateTime(2025, 1, 1), EndDate = new DateTime(2025, 4, 30) },
            new() { SemesterId = 2, SemesterName = "Summer 2025", StartDate = new DateTime(2025, 5, 1), EndDate = new DateTime(2025, 8, 31) },
            new() { SemesterId = 3, SemesterName = "Fall 2025", StartDate = new DateTime(2025, 9, 1), EndDate = new DateTime(2025, 12, 31) },
            new() { SemesterId = 4, SemesterName = "Spring 2026", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 4, 30) },
            new() { SemesterId = 5, SemesterName = "Summer 2026", StartDate = new DateTime(2026, 5, 1), EndDate = new DateTime(2026, 8, 31) },
        ];

        public static readonly Subject[] Subjects =
        [
            new() { SubjectId = 1, SubjectCode = "PRJ101", SubjectName = "Programming Fundamentals", Credit = 3 },
            new() { SubjectId = 2, SubjectCode = "DBI202", SubjectName = "Database Systems", Credit = 3 },
            new() { SubjectId = 3, SubjectCode = "NET301", SubjectName = "Web Development", Credit = 3 },
            new() { SubjectId = 4, SubjectCode = "OOP204", SubjectName = "Object-Oriented Programming", Credit = 4 },
            new() { SubjectId = 5, SubjectCode = "SWP391", SubjectName = "Software Engineering Project", Credit = 5 },
            new() { SubjectId = 6, SubjectCode = "MAD101", SubjectName = "Mathematics for Computing", Credit = 3 },
            new() { SubjectId = 7, SubjectCode = "ALG201", SubjectName = "Algorithms", Credit = 3 },
            new() { SubjectId = 8, SubjectCode = "OSG202", SubjectName = "Operating Systems", Credit = 3 },
            new() { SubjectId = 9, SubjectCode = "SEM301", SubjectName = "Requirements Engineering", Credit = 3 },
            new() { SubjectId = 10, SubjectCode = "TEST401", SubjectName = "Software Testing", Credit = 3 },
        ];

        public static readonly Course[] Courses =
        [
            new() { CourseId = 1, CourseName = "SE-1 Spring", SemesterId = 1 },
            new() { CourseId = 2, CourseName = "SE-2 Spring", SemesterId = 1 },
            new() { CourseId = 3, CourseName = "SE-1 Summer", SemesterId = 2 },
            new() { CourseId = 4, CourseName = "SE-2 Summer", SemesterId = 2 },
            new() { CourseId = 5, CourseName = "SE-1 Fall", SemesterId = 3 },
            new() { CourseId = 6, CourseName = "SE-2 Fall", SemesterId = 3 },
            new() { CourseId = 7, CourseName = "SE-1 Spring 2026", SemesterId = 4 },
            new() { CourseId = 8, CourseName = "SE-2 Spring 2026", SemesterId = 4 },
            new() { CourseId = 9, CourseName = "SE-1 Summer 2026", SemesterId = 5 },
            new() { CourseId = 10, CourseName = "SE-2 Summer 2026", SemesterId = 5 },
            new() { CourseId = 11, CourseName = "DB Spring 1", SemesterId = 1 },
            new() { CourseId = 12, CourseName = "DB Spring 2", SemesterId = 1 },
            new() { CourseId = 13, CourseName = "WEB Summer 1", SemesterId = 2 },
            new() { CourseId = 14, CourseName = "WEB Summer 2", SemesterId = 2 },
            new() { CourseId = 15, CourseName = "ALG Fall 1", SemesterId = 3 },
            new() { CourseId = 16, CourseName = "ALG Fall 2", SemesterId = 3 },
            new() { CourseId = 17, CourseName = "OS Spring 1", SemesterId = 4 },
            new() { CourseId = 18, CourseName = "OS Spring 2", SemesterId = 4 },
            new() { CourseId = 19, CourseName = "TEST Summer 1", SemesterId = 5 },
            new() { CourseId = 20, CourseName = "TEST Summer 2", SemesterId = 5 },
        ];

        public static readonly Student[] Students = Enumerable.Range(1, 50)
            .Select(i => new Student
            {
                StudentId = i,
                StudentCode = $"SE{i + 19800:D5}",
                FullName = $"Student {i:00}",
                Email = $"student{i:00}@example.com",
                Phone = $"+8490{i:D7}",
                DateOfBirth = new DateTime(2000 + (i % 5), (i % 12) + 1, (i % 28) + 1)
            })
            .ToArray();

        public static readonly Enrollment[] Enrollments = Enumerable.Range(1, 500)
            .Select(i => new Enrollment
            {
                EnrollmentId = i,
                StudentId = ((i - 1) % 50) + 1,
                CourseId = ((i - 1) % 20) + 1,
                EnrollDate = new DateTime(2025, ((i - 1) % 12) + 1, ((i - 1) % 28) + 1),
                Status = i % 3 == 0 ? "Completed" : i % 3 == 1 ? "Active" : "Dropped"
            })
            .ToArray();
    }
}
