-- Run this script in SQL Server Management Studio (SSMS)
IF DB_ID('LaligaDB') IS NULL
BEGIN
    CREATE DATABASE LaligaDB;
END
GO

USE LaligaDB;
GO

IF OBJECT_ID('dbo.Matches', 'U') IS NOT NULL DROP TABLE dbo.Matches;
IF OBJECT_ID('dbo.Players', 'U') IS NOT NULL DROP TABLE dbo.Players;
IF OBJECT_ID('dbo.Teams', 'U') IS NOT NULL DROP TABLE dbo.Teams;
GO

CREATE TABLE dbo.Teams (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(250) NOT NULL,
    Points INT NOT NULL DEFAULT 0
);

CREATE TABLE dbo.Players (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(250) NOT NULL,
    Position VARCHAR(100) NOT NULL,
    TeamId INT NOT NULL FOREIGN KEY REFERENCES dbo.Teams(Id) ON DELETE CASCADE
);

CREATE TABLE dbo.Matches (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HomeTeamId INT NOT NULL FOREIGN KEY REFERENCES dbo.Teams(Id),
    AwayTeamId INT NOT NULL FOREIGN KEY REFERENCES dbo.Teams(Id),
    HomeGoals INT NOT NULL,
    AwayGoals INT NOT NULL
);
GO

-- Initial data migrated from teams.txt and players.txt
INSERT INTO dbo.Teams (Name, Points) VALUES
('FCB', 0),
('RM', 0),
('ATM', 0);

INSERT INTO dbo.Players (Name, Position, TeamId) VALUES
('Lewa', 'st', 1),
('pedri', 'cm', 1),
('FDJ', 'cm', 1),
('Cubarsi', 'def', 1),
('Joan', 'gk', 1),
('Mbapee', 'st', 2),
('velverde', 'rb', 2),
('vini', 'lw', 2),
('konate', 'def', 2),
('courtois', 'gk', 2);
GO
