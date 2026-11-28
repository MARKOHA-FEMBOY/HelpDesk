-- HelpDesk PR09: schema and synthetic seed data
-- Run using sqlcmd -b -i HelpDesk_Student.sql on a fresh database.
USE master;
GO
CREATE DATABASE HelpDesk_Student;
GO
USE HelpDesk_Student;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
CREATE TABLE dbo.Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE dbo.Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);
CREATE TABLE dbo.Priorities (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    SortOrder INT NOT NULL
);
CREATE TABLE dbo.Statuses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE dbo.Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    RoleId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id)
);
CREATE TABLE dbo.Tickets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    CategoryId INT NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    PriorityId INT NOT NULL,
    StatusId INT NOT NULL,
    AssignedUserId INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_Tickets_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Tickets_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id),
    CONSTRAINT FK_Tickets_Priorities FOREIGN KEY (PriorityId) REFERENCES dbo.Priorities(Id),
    CONSTRAINT FK_Tickets_Statuses FOREIGN KEY (StatusId) REFERENCES dbo.Statuses(Id),
    CONSTRAINT FK_Tickets_AssignedUser FOREIGN KEY (AssignedUserId) REFERENCES dbo.Users(Id)
);
INSERT INTO dbo.Roles (Name) VALUES (N'Пользователь'), (N'Специалист'), (N'Администратор');
INSERT INTO dbo.Categories (Name) VALUES (N'Оборудование'), (N'Программное обеспечение'), (N'Сеть'), (N'Учётная запись'), (N'Периферия'), (N'Другое');
INSERT INTO dbo.Priorities (Name, SortOrder) VALUES (N'Низкий',1), (N'Средний',2), (N'Высокий',3);
INSERT INTO dbo.Statuses (Name) VALUES (N'Новая'), (N'В работе'), (N'Выполнена'), (N'Отклонена');
INSERT INTO dbo.Users (Login, PasswordHash, FullName, RoleId, IsActive) VALUES
(N'admin',N'TEMP_ADMIN',N'Администратор системы',3,1),
(N'support1',N'TEMP_SUPPORT',N'Специалист технической поддержки',2,1),
(N'user1',N'TEMP_USER',N'Тестовый пользователь',1,1);
INSERT INTO dbo.Tickets (UserId, CategoryId, Description, PriorityId, StatusId, AssignedUserId) VALUES
(3,3,N'Нет доступа в Интернет',3,1,NULL),
(3,2,N'Не запускается Microsoft Word',2,2,2),
(3,1,N'Не включается компьютер',3,2,2),
(3,5,N'Не работает принтер',2,1,NULL),
(3,4,N'Не удаётся войти в учётную запись',3,4,2);
COMMIT TRANSACTION;
GO
SELECT name AS TableName FROM sys.tables ORDER BY name;
GO
