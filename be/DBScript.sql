CREATE TABLE [User]
(
	Id INT PRIMARY KEY IDENTITY(1,1),
	Username NVARCHAR(50) NOT NULL,
	Password NVARCHAR(256) NOT NULL, 
	IsAdmin TINYINT DEFAULT 0,
	CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Employee
(
        Id INT PRIMARY KEY IDENTITY(1,1),
        [Name] NVARCHAR(256) NOT NULL,
		Surname  NVARCHAR(256) NOT NULL,
		Department NVARCHAR(100) ,
        Position NVARCHAR(256),
		HireTime DATETIME NOT NULL DEFAULT GETDATE()
);

INSERT INTO Employee ([Name], Surname, Department,Position,  HireTime)
VALUES
('Ivan', 'Iviæ', 'IT', 'Dev','2020-01-15'),
('Ana', 'Aniæ', 'HR','HR', '2019-07-10'),
('Marko', 'Markiæ',  'Finance','Accountant' ,'2018-03-05');