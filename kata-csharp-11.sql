USE master;
GO

-- Drop database if it already exists
IF DB_ID('TaskDb') IS NOT NULL
BEGIN
    ALTER DATABASE TaskDb
    SET SINGLE_USER
    WITH ROLLBACK IMMEDIATE;

    DROP DATABASE TaskDb;
END
GO

-- Create database
CREATE DATABASE TaskDb;
GO

USE TaskDb;
GO

-- Create Tasks table
CREATE TABLE Tasks
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    IsDone BIT NOT NULL DEFAULT 0,
    Priority INT NOT NULL
);
GO

-- Seed sample data
INSERT INTO Tasks (Title, IsDone, Priority)
VALUES
('Fix login bug', 0, 3),
('Prepare weekly report', 0, 2),
('Refactor old module', 1, 2),
('Plan sprint backlog', 0, 4),
('Clean up test data', 1, 1);
GO