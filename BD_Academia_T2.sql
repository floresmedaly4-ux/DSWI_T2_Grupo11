-- DESARROLLO DE SERVICIOS WEB I - T2
-- Base de datos: BD_Academia_T2

-- 01. Creación de la base de datos
CREATE DATABASE BD_Academia_T2;
GO

USE BD_Academia_T2;
GO

-- 02. Creación de la tabla Students
CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- 03. Creación de la tabla Courses
CREATE TABLE Courses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Credit INT NOT NULL,
    Description NVARCHAR(255)
);
GO

-- 04. Creación de la tabla StudentCourses
CREATE TABLE StudentCourses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
);
GO

-- 05. Inserción de cursos iniciales
INSERT INTO Courses (Name, Credit, Description) VALUES
(N'Matemáticas', 5, N'Curso básico de matemáticas'),
(N'Programación', 4, N'Introducción a la programación en C#'),
(N'Historia', 3, N'Historia mundial moderna');
GO

-- 06. Verificación de los cursos registrados
SELECT * FROM Courses;
GO