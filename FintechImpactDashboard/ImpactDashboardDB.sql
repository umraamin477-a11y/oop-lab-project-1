USE master;
GO

IF DB_ID('ImpactDashboardDB') IS NOT NULL
BEGIN
    ALTER DATABASE ImpactDashboardDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ImpactDashboardDB;
END
GO

CREATE DATABASE ImpactDashboardDB;
GO

USE ImpactDashboardDB;
GO

CREATE TABLE Students (
    StudentId INT PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Department NVARCHAR(100) NOT NULL
);

CREATE TABLE Donations (
    DonationId INT PRIMARY KEY,
    DonorName NVARCHAR(100) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    DonationDate DATE NOT NULL
);

CREATE TABLE Disbursements (
    DisbursementId INT PRIMARY KEY,
    StudentId INT NOT NULL FOREIGN KEY REFERENCES Students(StudentId),
    Amount DECIMAL(18,2) NOT NULL,
    DisbursementDate DATE NOT NULL
);

CREATE TABLE AcademicResults (
    ResultId INT PRIMARY KEY,
    StudentId INT NOT NULL FOREIGN KEY REFERENCES Students(StudentId),
    Semester NVARCHAR(20) NOT NULL,
    GPA DECIMAL(3,2) NOT NULL
);
GO

INSERT INTO Students VALUES
(1, 'Ayesha Khan', 'Computer Science'),
(2, 'Bilal Ahmed', 'Business Administration'),
(3, 'Fatima Noor', 'Electrical Engineering'),
(4, 'Hamza Ali', 'Software Engineering'),
(5, 'Sara Malik', 'Economics');

INSERT INTO Donations VALUES
(1, 'Al-Noor Foundation', 250000, '2026-01-10'),
(2, 'Tech Alumni Fund', 200000, '2026-02-15'),
(3, 'Hope Trust', 150000, '2026-03-20'),
(4, 'Anonymous Donor', 100000, '2026-04-05');

INSERT INTO Disbursements VALUES
(1, 1, 84000, '2026-02-01'),
(2, 2, 84000, '2026-02-01'),
(3, 3, 84000, '2026-02-01'),
(4, 4, 84000, '2026-02-01'),
(5, 5, 84000, '2026-02-01');

INSERT INTO AcademicResults VALUES
(1, 1, 'Semester 1', 3.40), (2, 1, 'Semester 2', 3.55), (3, 1, 'Semester 3', 3.70),
(4, 2, 'Semester 1', 3.10), (5, 2, 'Semester 2', 3.25), (6, 2, 'Semester 3', 3.35),
(7, 3, 'Semester 1', 3.60), (8, 3, 'Semester 2', 3.65), (9, 3, 'Semester 3', 3.80),
(10, 4, 'Semester 1', 2.90), (11, 4, 'Semester 2', 3.05), (12, 4, 'Semester 3', 3.20),
(13, 5, 'Semester 1', 3.30), (14, 5, 'Semester 2', 3.45), (15, 5, 'Semester 3', 3.50);
GO

SELECT
    (SELECT SUM(Amount) FROM Donations) AS TotalRaised,
    (SELECT SUM(Amount) FROM Disbursements) AS TotalDisbursed,
    (SELECT COUNT(DISTINCT StudentId) FROM Disbursements) AS StudentsSupported;
GO