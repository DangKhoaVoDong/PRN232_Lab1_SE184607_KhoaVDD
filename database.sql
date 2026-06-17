CREATE DATABASE PRN232_LMS_SE184607;
GO
USE PRN232_LMS_SE184607;
GO

CREATE TABLE Semester (
    SemesterId INT IDENTITY(1,1) PRIMARY KEY,
    SemesterName NVARCHAR(100) NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL
);

CREATE TABLE Subject (
    SubjectId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectCode VARCHAR(20) NOT NULL UNIQUE,
    SubjectName NVARCHAR(100) NOT NULL,
    Credit INT NOT NULL
);

CREATE TABLE Course (
    CourseId INT IDENTITY(1,1) PRIMARY KEY,
    CourseName NVARCHAR(100) NOT NULL,
    SemesterId INT FOREIGN KEY REFERENCES Semester(SemesterId)
);

CREATE TABLE Student (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    DateOfBirth DATETIME NOT NULL
);

CREATE TABLE Enrollment (
    EnrollmentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT FOREIGN KEY REFERENCES Student(StudentId),
    CourseId INT FOREIGN KEY REFERENCES Course(CourseId),
    EnrollDate DATETIME NOT NULL,
    Status VARCHAR(20) NOT NULL
);
GO

INSERT INTO Semester (SemesterName, StartDate, EndDate) VALUES 
('SPRING 2025', '2025-01-01', '2025-04-30'),
('SUMMER 2025', '2025-05-01', '2025-08-31'),
('FALL 2025', '2025-09-01', '2025-12-31'),
('SPRING 2026', '2026-01-01', '2026-04-30'),
('SUMMER 2026', '2026-05-01', '2026-08-31');

INSERT INTO Subject (SubjectCode, SubjectName, Credit) VALUES 
('PRN232', 'RESTful API with .NET', 3),
('PRN212', 'Advanced C#', 3),
('EXE101', 'Startup Project I', 2),
('EXE201', 'Startup Project II', 2),
('SWD392', 'Software Architecture', 3),
('SWE201', 'Software Requirement', 3),
('PRU212', 'Game Development with Unity', 3),
('PRU221', '3D Level Design', 3),
('AWS101', 'Cloud Computing Basics', 3),
('TAR101', 'Introduction to Psychology', 2);

DECLARE @i INT = 1;
WHILE @i <= 20
BEGIN
    INSERT INTO Course (CourseName, SemesterId) 
    VALUES (N'LMS_Course_Class_' + CAST(@i AS VARCHAR), ((@i - 1) % 5) + 1);
    SET @i = @i + 1;
END;

DECLARE @s INT = 1;
WHILE @s <= 50
BEGIN
    INSERT INTO Student (FullName, Email, DateOfBirth)
    VALUES (
        N'Nguyen Van Student ' + CAST(@s AS VARCHAR), 
        'student' + CAST(@s AS VARCHAR) + '@fpt.edu.vn', 
        '2004-05-15'
    );
    SET @s = @s + 1;
END;

DECLARE @e INT = 1;
WHILE @e <= 500
BEGIN
    INSERT INTO Enrollment (StudentId, CourseId, EnrollDate, Status)
    VALUES (
        (ABS(CHECKSUM(NEWID())) % 50) + 1,
        (ABS(CHECKSUM(NEWID())) % 20) + 1,
        GETDATE(), 
        CASE 
            WHEN @e % 3 = 0 THEN 'Active' 
            WHEN @e % 3 = 1 THEN 'Completed' 
            ELSE 'Dropped' 
        END
    );
    SET @e = @e + 1;
END;
GO
