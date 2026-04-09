USE [StudyDB];
GO

CREATE TABLE dbo.Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    PasswordSalt NVARCHAR(128) NOT NULL,
    [Role] NVARCHAR(32) NOT NULL CHECK ([Role] IN ('Student', 'Teacher', 'Administrator')),
    GroupName NVARCHAR(50) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Courses
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1000) NULL,
    SemesterName NVARCHAR(100) NULL,
    GroupName NVARCHAR(50) NULL,
    TeacherId INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Courses_Teacher FOREIGN KEY (TeacherId) REFERENCES dbo.Users(Id)
);
GO

CREATE TABLE dbo.CourseStudents
(
    CourseId INT NOT NULL,
    StudentId INT NOT NULL,
    EnrolledAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT PK_CourseStudents PRIMARY KEY (CourseId, StudentId),
    CONSTRAINT FK_CourseStudents_Course FOREIGN KEY (CourseId) REFERENCES dbo.Courses(Id) ON DELETE CASCADE,
    CONSTRAINT FK_CourseStudents_Student FOREIGN KEY (StudentId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
GO

CREATE TABLE dbo.Assignments
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CourseId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Requirements NVARCHAR(1000) NULL,
    AttachmentPath NVARCHAR(400) NULL,
    AttachmentOriginalName NVARCHAR(255) NULL,
    DeadlineAt DATETIME2 NOT NULL,
    MaxScore DECIMAL(10,2) NOT NULL,
    CreatedByUserId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Assignments_Course FOREIGN KEY (CourseId) REFERENCES dbo.Courses(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Assignments_User FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(Id)
);
GO

CREATE TABLE dbo.Submissions
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssignmentId INT NOT NULL,
    StudentId INT NOT NULL,
    FilePath NVARCHAR(400) NOT NULL,
    OriginalFileName NVARCHAR(255) NOT NULL,
    Notes NVARCHAR(500) NULL,
    SubmittedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    AttemptNumber INT NOT NULL,
    IsLate BIT NOT NULL DEFAULT 0,
    Score DECIMAL(10,2) NULL,
    TeacherComment NVARCHAR(1000) NULL,
    GradedAt DATETIME2 NULL,
    CheckedByTeacherId INT NULL,
    CONSTRAINT FK_Submissions_Assignment FOREIGN KEY (AssignmentId) REFERENCES dbo.Assignments(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Submissions_Student FOREIGN KEY (StudentId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Submissions_Teacher FOREIGN KEY (CheckedByTeacherId) REFERENCES dbo.Users(Id),
    CONSTRAINT UQ_Submissions_Attempt UNIQUE (AssignmentId, StudentId, AttemptNumber)
);
GO

CREATE TABLE dbo.Notifications
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    NotificationType NVARCHAR(50) NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Notifications_User FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
GO
