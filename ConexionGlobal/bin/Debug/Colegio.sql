USE master;
GO
CREATE DATABASE Colegio;
GO
USE Colegio;
GO
CREATE TABLE Usuarios(
	IdUsuario int identity(1,1),
	NombreUsuario varchar(50) not null,
	Clave varchar(100) not null,
	Rol varchar(20) not null,
	FechaRegistro DATETIME DEFAULT GETDATE(),
	CONSTRAINT pk_Usuarios
		PRIMARY KEY (IdUsuario),
	CONSTRAINT uq_Usuario
		UNIQUE (NombreUsuario)
);

GO
CREATE TABLE Docentes(
	IdDocente int identity(1,1),
	IdUsuario int not null,
	Nombre varchar(50) not null,
	Documento varchar(20),
	Email varchar(40),
	Telefono varchar(20),
	CONSTRAINT Pk_Docente
		PRIMARY KEY (IdDocente),
	CONSTRAINT Fk_Usuario_Docentes 
		FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
			ON UPDATE CASCADE
			ON DELETE CASCADE,
	CONSTRAINT UQ_Documento_Docentes 
		UNIQUE(Documento)
);

GO
CREATE TABLE Estudiantes(
	IdEstudiante int identity(1,1),
	IdUsuario int not null,
	Nombre varchar(50) not null,
	Documento varchar(20),
	Edad int not null,
	Email varchar(40),
	Telefono varchar(20),
	FechaRegistro DATETIME DEFAULT GETDATE(),
	IdDocente int not null,
	CONSTRAINT Pk_Estudiante
		PRIMARY KEY(IdEstudiante),
	CONSTRAINT UQ_Documento_Estudiante
		UNIQUE (Documento),
	CONSTRAINT Fk_Docente_Estudiante
		FOREIGN KEY (IdDocente) REFERENCES Docentes(IdDocente)
		ON UPDATE CASCADE
		ON DELETE CASCADE,
	CONSTRAINT Fk_Estudiantes_Usuarios
		FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
			ON UPDATE NO ACTION
			ON DELETE NO ACTION,
	CONSTRAINT UQ_IdUsuario UNIQUE (IdUsuario)
);

GO
CREATE TABLE Cursos(
	IdCurso int identity(1,1),
	Nombre varchar(30) not null,
	CodigoCurso varchar(20) UNIQUE,
	IdDocente int not null,
	CONSTRAINT Pk_Cursos PRIMARY KEY(IdCurso),
	CONSTRAINT Fk_Docente_Curso
		FOREIGN KEY(IdDocente) REFERENCES Docentes(IdDocente)
		ON UPDATE CASCADE
		ON DELETE CASCADE
);

GO
CREATE TABLE Notas(
	IdNota int identity(1,1),
	IdEstudiante int not null,
	IdCurso int not null,
	Nota decimal(4,2) not null,
	FechaRegistro DATETIME DEFAULT GETDATE(),

	CONSTRAINT Pk_Notas PRIMARY KEY(IdNota),
	CONSTRAINT Fk_Estudiante_Notas
		FOREIGN KEY(IdEstudiante) REFERENCES Estudiantes(IdEstudiante)
			ON UPDATE CASCADE
			ON DELETE CASCADE,
	CONSTRAINT Fk_Curso_Notas
		FOREIGN KEY (IdCurso) REFERENCES Cursos(IdCurso)
			ON UPDATE NO ACTION
			ON DELETE NO ACTION
);

GO
INSERT INTO Usuarios (NombreUsuario, Clave, Rol)
VALUES ('admin01', 'admin123', 'Admin'),
       ('docente01', 'docente123', 'Docente'),
	   ('estudiante01', 'clave123', 'Estudiante');

GO
INSERT INTO Docentes (IdUsuario, Nombre, Documento, Email, Telefono)
VALUES (2, 'Laura Gómez', '1002003001', 'laura@colegio.com', '3001234567'),
       (1, 'Carlos Pérez', '1002003002', 'carlos@colegio.com', '3019876543');

GO
INSERT INTO Estudiantes (IdUsuario, Nombre, Documento, Edad, Email, Telefono, IdDocente)
VALUES (3, 'Andrés Rojas', '1056789015', 16, 'andres@colegio.com', '3029988776', 1);

GO
INSERT INTO Cursos (Nombre, CodigoCurso, IdDocente)
VALUES ('Matemáticas', 'MAT101', 1),
       ('Historia', 'HIS201', 2);

GO
INSERT INTO Notas (IdEstudiante, IdCurso, Nota)
VALUES (1, 1, 4.5);
       

GO