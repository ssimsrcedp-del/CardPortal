IF DB_ID('CardPortalDb') IS NULL CREATE DATABASE CardPortalDb;
GO
USE CardPortalDb;
GO
IF OBJECT_ID('dbo.Users') IS NULL
CREATE TABLE dbo.Users(
    UserId       INT IDENTITY PRIMARY KEY,
    UserName     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL
);
IF OBJECT_ID('dbo.CardHolders') IS NULL
CREATE TABLE dbo.CardHolders(
    CardHolderId     INT IDENTITY PRIMARY KEY,
    CardNumber       NVARCHAR(30)  NOT NULL UNIQUE,
    HolderName       NVARCHAR(100) NOT NULL,
    DateOfBirth      DATE          NULL,
    Gender           NVARCHAR(10)  NULL,
    Phone            NVARCHAR(20)  NULL,
    Email            NVARCHAR(100) NULL,
    Address          NVARCHAR(300) NULL,
    RegistrationDate DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE)
);
IF OBJECT_ID('dbo.FamilyMembers') IS NULL
CREATE TABLE dbo.FamilyMembers(
    FamilyMemberId INT IDENTITY PRIMARY KEY,
    CardHolderId   INT NOT NULL REFERENCES dbo.CardHolders(CardHolderId) ON DELETE CASCADE,
    MemberName     NVARCHAR(100) NOT NULL,
    Relationship   NVARCHAR(30)  NOT NULL,
    DateOfBirth    DATE NULL,
    Gender         NVARCHAR(10) NULL,
    Phone          NVARCHAR(20) NULL
);
CREATE INDEX IX_CardHolders_Name ON dbo.CardHolders(HolderName);
CREATE INDEX IX_CardHolders_RegDate ON dbo.CardHolders(RegistrationDate);
-- Default admin (admin / Admin@123) is created automatically on first run.
