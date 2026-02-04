CREATE DATABASE CRUDDB;

USE CRUDDB;

CREATE TABLE AppUsers (
    Id INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50),
    Password NVARCHAR(50)
);

INSERT INTO AppUsers VALUES ('admin','admin');

CREATE TABLE Users (
    Id INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50),
    Email NVARCHAR(100),
    Mobile NVARCHAR(20),
    Country NVARCHAR(50),
    ProfileImage NVARCHAR(200),
    CreatedAt DATETIME
);

CREATE PROCEDURE sp_LoginUser
    @Username NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SELECT COUNT(*) FROM AppUsers
    WHERE Username=@Username AND Password=@Password
END
GO

CREATE PROCEDURE sp_InsertUser
    @Username NVARCHAR(50),
    @Email NVARCHAR(100),
    @Mobile NVARCHAR(20),
    @Country NVARCHAR(50),
    @ProfileImage NVARCHAR(200)
AS
BEGIN
    INSERT INTO Users(Username,Email,Mobile,Country,ProfileImage,CreatedAt)
    VALUES (@Username,@Email,@Mobile,@Country,@ProfileImage,GETDATE())
END
GO

CREATE PROCEDURE sp_GetAllUsers
AS
BEGIN
    SELECT * FROM Users ORDER BY CreatedAt DESC
END
GO

CREATE PROCEDURE sp_DeleteUser
    @Id INT
AS
BEGIN
    DELETE FROM Users WHERE Id=@Id
END
GO

CREATE PROCEDURE sp_GetTotalUsers
AS
BEGIN
    SELECT COUNT(*) FROM Users
END
GO

CREATE PROCEDURE sp_GetLastFiveUsers
AS
BEGIN
    SELECT TOP 5 * FROM Users ORDER BY CreatedAt DESC
END
GO

INSERT INTO Users (Username, Email, Mobile, Country, ProfileImage, CreatedAt)
VALUES
('Rahul Sharma', 'rahul@gmail.com', '9876543210', 'India', '/Uploads/user1.jpg', GETDATE()),
('Anita Verma', 'anita@gmail.com', '9876543211', 'India', '/Uploads/user2.jpg', GETDATE()),
('John Smith', 'john@gmail.com', '9876543212', 'USA', '/Uploads/user3.jpg', GETDATE()),
('Maria Garcia', 'maria@gmail.com', '9876543213', 'Spain', '/Uploads/user4.jpg', GETDATE()),
('David Brown', 'david@gmail.com', '9876543214', 'UK', '/Uploads/user5.jpg', GETDATE()), 
('Suresh Kumar', 'suresh@gmail.com', '9876543215', 'India', '/Uploads/user6.jpg', GETDATE()),
('Emma Wilson', 'emma@gmail.com', '9876543216', 'Canada', '/Uploads/user7.jpg', GETDATE());

CREATE PROCEDURE sp_GetUserById
    @Id INT
AS
BEGIN
    SELECT
        Id,Username,Email,Mobile,Country,ProfileImage
    FROM Users
    WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_UpdateUser
    @Id INT,
    @Username NVARCHAR(50),
    @Email NVARCHAR(100),
    @Mobile NVARCHAR(20),
    @Country NVARCHAR(50),
    @ProfileImage NVARCHAR(200)
AS
BEGIN
    UPDATE Users
    SET
        Username = @Username,
        Email = @Email,
        Mobile = @Mobile,
        Country = @Country,
        ProfileImage = @ProfileImage
    WHERE Id = @Id
END
GO
