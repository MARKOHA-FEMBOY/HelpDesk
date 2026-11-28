USE HelpDesk_Student;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE dbo.Users SET PasswordHash=N'100000:th4tWg3v9jFFSTEYZieAIg==:RRUTrYLV4sF/zoZRkZqJob5ZnsgxCp5vrTX0Ctk+Kng=' WHERE Login=N'admin' AND PasswordHash=N'TEMP_ADMIN';
UPDATE dbo.Users SET PasswordHash=N'100000:viH8UcyIOyTFSs4Vncszvw==:wRj+LgmbUfmkXPFe+x0uA4wyrQrJ9AZ8nZghuPLOPuc=' WHERE Login=N'support1' AND PasswordHash=N'TEMP_SUPPORT';
UPDATE dbo.Users SET PasswordHash=N'100000:BHTwLj0bwGLaajBryQxF5Q==:eudsK+GQRO+uZpHOzmeZXQuA2Fp1B6OeJK2kjw4ackY=' WHERE Login=N'user1' AND PasswordHash=N'TEMP_USER';
COMMIT TRANSACTION;
SELECT u.Login,u.FullName,r.Name AS RoleName,u.IsActive,CASE WHEN u.PasswordHash LIKE N'100000:%' THEN N'PBKDF2' ELSE N'OTHER' END AS PasswordType FROM dbo.Users u JOIN dbo.Roles r ON r.Id=u.RoleId ORDER BY u.Id;
GO
