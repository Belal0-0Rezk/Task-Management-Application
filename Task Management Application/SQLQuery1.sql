create database TaskDB
go 

create TABLE Tasks (
    TaskID          INT PRIMARY KEY IDENTITY(1,1), -- Auto-incrementing ID
    Title           NVARCHAR(200) NOT NULL,
    Employee        NVARCHAR(200) NOT NULL,
    [Description]   NVARCHAR(MAX), -- Optional
    [Status]        NVARCHAR(50) NOT NULL CHECK (Status IN ('Pending', 'In Progress', 'Completed')),
);

create TABLE [User] (
    UserID      INT PRIMARY KEY IDENTITY(1,1), -- Auto-incrementing ID
    TaskID      INT references Tasks(TaskID), -- Auto-incrementing ID
    [Name]      NVARCHAR(100) NOT NULL,
    [Password] NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(255) NOT NULL UNIQUE,
    [Role]      NVARCHAR(50) NOT NULL CHECK ([Role] IN ('Manager', 'Employee'))
);

INSERT INTO [User] ([Name], [Password], [Email], [Role])
VALUES ('Sd', '123456@SD', 'alice.sajohnson@example.com', 'Employee') , 
('lab', 'Lab123', 'alie.sjohnson@example.com', 'Employee') ,
('Belal', 'mm', 'alice.sajnson@example.com', 'Manager');

INSERT INTO Tasks (Employee,Title,[Description], [Status])
VALUES ('Belal','Prepare Monthly Report', 'Compile financial data and create summary', 'Pending');
    

select * from [Tasks]

