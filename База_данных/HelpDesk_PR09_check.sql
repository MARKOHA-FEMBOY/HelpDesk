-- Read-only check of the six tables and joined ticket data.
SET NOCOUNT ON;
SELECT DB_NAME() AS DatabaseName;
SELECT name AS TableName FROM sys.tables ORDER BY name;
SELECT 'Roles' AS TableName, COUNT(*) AS RecordCount FROM dbo.Roles
UNION ALL SELECT 'Categories', COUNT(*) FROM dbo.Categories
UNION ALL SELECT 'Priorities', COUNT(*) FROM dbo.Priorities
UNION ALL SELECT 'Statuses', COUNT(*) FROM dbo.Statuses
UNION ALL SELECT 'Users', COUNT(*) FROM dbo.Users
UNION ALL SELECT 'Tickets', COUNT(*) FROM dbo.Tickets;
SELECT t.Id, u.FullName AS [Пользователь], c.Name AS [Категория],
       t.Description AS [Описание], p.Name AS [Приоритет],
       s.Name AS [Статус], CONVERT(date,t.CreatedAt) AS [Дата]
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u ON t.UserId = u.Id
INNER JOIN dbo.Categories AS c ON t.CategoryId = c.Id
INNER JOIN dbo.Priorities AS p ON t.PriorityId = p.Id
INNER JOIN dbo.Statuses AS s ON t.StatusId = s.Id
ORDER BY t.Id;
GO
