CREATE DATABASE IF NOT EXISTS ImpactDashboardDB;
USE ImpactDashboardDB;

CREATE TABLE IF NOT EXISTS Module3Scholarships (
    ScholarshipId INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(200) NOT NULL,
    Description TEXT NULL,
    Field VARCHAR(100) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Seats INT NOT NULL,
    MinCgpa DECIMAL(3,2) NOT NULL,
    Deadline DATE NOT NULL,
    CreatedBy VARCHAR(100) NULL,
    IsActive BOOLEAN NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS Students (
    StudentId INT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Department VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS Donations (
    DonationId INT PRIMARY KEY,
    DonorName VARCHAR(100) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    DonationDate DATE NOT NULL
);

CREATE TABLE IF NOT EXISTS Disbursements (
    DisbursementId INT PRIMARY KEY,
    StudentId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    DisbursementDate DATE NOT NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId)
);

CREATE TABLE IF NOT EXISTS AcademicResults (
    ResultId INT PRIMARY KEY,
    StudentId INT NOT NULL,
    Semester VARCHAR(20) NOT NULL,
    GPA DECIMAL(3,2) NOT NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId)
);

ALTER TABLE AcademicResults MODIFY Semester VARCHAR(20) NOT NULL;

INSERT IGNORE INTO Module3Scholarships
(ScholarshipId, Title, Description, Field, Amount, Seats, MinCgpa, Deadline, CreatedBy) VALUES
(1,'Merit Excellence Award','Demo record','IT',50000,10,3.50,'2027-01-31','Admin'),
(2,'Need-based Grant','Demo record','Business',40000,8,3.00,'2027-02-28','Admin'),
(3,'FinTech Leadership Award','Demo record','FinTech',60000,5,3.20,'2027-03-31','Admin');

INSERT IGNORE INTO Students VALUES
(1,'Ayesha Khan','Computer Science'),
(2,'Bilal Ahmed','Business Administration'),
(3,'Fatima Noor','Electrical Engineering'),
(4,'Hamza Ali','Software Engineering'),
(5,'Sara Malik','Economics');

INSERT IGNORE INTO Donations VALUES
(1,'Al-Noor Foundation',250000,'2026-01-10'),
(2,'Tech Alumni Fund',200000,'2026-02-15'),
(3,'Hope Trust',150000,'2026-03-20'),
(4,'Anonymous Donor',100000,'2026-04-05');

INSERT IGNORE INTO Disbursements VALUES
(1,1,84000,'2026-02-01'),(2,2,84000,'2026-02-01'),
(3,3,84000,'2026-02-01'),(4,4,84000,'2026-02-01'),
(5,5,84000,'2026-02-01');

INSERT IGNORE INTO AcademicResults VALUES
(1,1,'Semester 1',3.40),(2,1,'Semester 2',3.55),(3,1,'Semester 3',3.70),
(4,2,'Semester 1',3.10),(5,2,'Semester 2',3.25),(6,2,'Semester 3',3.35),
(7,3,'Semester 1',3.60),(8,3,'Semester 2',3.65),(9,3,'Semester 3',3.80),
(10,4,'Semester 1',2.90),(11,4,'Semester 2',3.05),(12,4,'Semester 3',3.20),
(13,5,'Semester 1',3.30),(14,5,'Semester 2',3.45),(15,5,'Semester 3',3.50);