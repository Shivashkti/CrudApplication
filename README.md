CRUD Web Application – ASP.NET MVC & SQL Server

Author: Shivashkti Yadav
Technologies: ASP.NET MVC, C#, SQL Server, ADO.NET, HTML/CSS, Bootstrap

Overview

This is a full-stack CRUD (Create, Read, Update, Delete) web application for managing user records. It features:
User authentication with secure login and logout
User management with the ability to create, view, edit, and delete users
Profile image upload functionality
Dashboard displaying total users and the last five registered users
The project demonstrates expertise in ASP.NET MVC development, database design using SQL Server stored procedures, secure authentication, file handling, and responsive UI design.

Key Features

User Authentication: Secure login and logout functionality
User Management (CRUD): Add, view, update, and delete users
Profile Image Upload: Users can upload and update profile pictures
Dashboard Analytics: Displays total users and the last five registered users
Database-Driven Operations: All data interactions are handled via SQL Server stored procedures

Technologies Used

Backend: C#, ASP.NET MVC, ADO.NET
Frontend: Razor Views, HTML, CSS, Bootstrap
Database: SQL Server (Tables & Stored Procedures)
File Handling: Profile image uploads saved on the server

Application Structure

Controllers:
UsersController – Handles CRUD operations for users
DashboardController – Handles dashboard statistics
AccountController – Manages login and logout functionality

Models:
AppUser - Represnts application user entity for login
User – Represents user entity

DAL (Data Access Layer):
DbHelper – Provides SQL Server database connection

Views:
Users/Index, Users/Create, Users/Edit
Dashboard/Index
Account/Login

Uploads Folder: Stores user profile images

Database Summary

Tables:
AppUsers – Stores admin login credentials
Users – Stores user information and profile images

Stored Procedures:

sp_LoginUser – Validates user login
sp_InsertUser – Adds a new user
sp_GetAllUsers – Retrieves all users
sp_UpdateUser – Updates user information
sp_DeleteUser – Deletes a user
sp_GetTotalUsers – Returns total user count

sp_GetLastFiveUsers – Retrieves last five registered users

sp_GetUserById – Fetches user details by ID
