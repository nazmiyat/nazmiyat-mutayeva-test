
BEGIN
DELETE FROM Employees;
INSERT INTO Employees (FullName, Position, Department, HireDate, Email, Phone, Salary, FileBlob, FilePath) VALUES
('James Smith', 'programmer', 'IT', '2025-11-25', 'jamesju@gmail.com', '0508583133', 12.5 , (CONVERT(VARBINARY(MAX), null)), ''),
('Robert Smith', 'director', 'IT', '2025-01-26', 'rs@gmail.com', '', 552.5 , (CONVERT(VARBINARY(MAX), null)), ''),
('John Smith', 'programmer', 'IT', '2025-11-25', 'naju@gmail.com', '0508883355', 12.5 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), ''),
('Michael Smith', 'piano', 'Music', '2024-07-25', 'naju@gmail.com', '', 120.0 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), ''),
('Maria Garsia', 'programmer', 'IT', '2025-11-25', 'maria@gmail.com', '', 12.5 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), ''),
('James Johnson', 'programmer', 'IT', '2025-11-25', 'jamesJ@gmail.com', '', 167.65 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), ''),
('David Johnson', 'programmer', 'IT', '2023-11-25', 'naju@gmail.com', '', 112.5 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), ''),
('Isaak Nyuton', 'scientist', 'Physics', '2025-11-30', 'naju@gmail.com', '0105559898', 12.5 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), ''),
('Isaak Nyuton', 'scientist', 'Physics', '2025-09-25', 'naju@gmail.com', '', 12.5 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), ''),
('Isaak Nyuton', 'scientist', 'Physics', '2021-11-25', 'naju@gmail.com', '', 122.5 , (CONVERT(VARBINARY(MAX),0x48656C6C6F)), '');
END



