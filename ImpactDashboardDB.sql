CREATE DATABASE IF NOT EXISTS ImpactDashboardDB;

USE ImpactDashboardDB;

-- 1. Students Table
CREATE TABLE IF NOT EXISTS Students (
    StudentId INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Department VARCHAR(100) NOT NULL
);


-- 2. Donations Table
CREATE TABLE IF NOT EXISTS Donations (
    DonationId INT AUTO_INCREMENT PRIMARY KEY,
    DonorName VARCHAR(100) NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    DonationDate DATE NOT NULL
);

-- 3. Disbursements Table
CREATE TABLE IF NOT EXISTS Disbursements (
    DisbursementId INT AUTO_INCREMENT PRIMARY KEY,
    StudentId INT NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    DisbursementDate DATE NOT NULL,
    FOREIGN KEY (StudentId)
        REFERENCES Students(StudentId)
);

-- 4. AcademicResults Table
CREATE TABLE IF NOT EXISTS AcademicResults (
    ResultId INT AUTO_INCREMENT PRIMARY KEY,
    StudentId INT NOT NULL,
    Semester INT NOT NULL,
    GPA DECIMAL(3,2) NOT NULL,
    FOREIGN KEY (StudentId)
        REFERENCES Students(StudentId)
);
USE ImpactDashboardDB;
SHOW DATABASES;