-- Create per-module databases
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MFS_Members')
    CREATE DATABASE MFS_Members;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MFS_Loans')
    CREATE DATABASE MFS_Loans;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MFS_Collections')
    CREATE DATABASE MFS_Collections;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MFS_Savings')
    CREATE DATABASE MFS_Savings;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MFS_Accounting')
    CREATE DATABASE MFS_Accounting;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MFS_Reporting')
    CREATE DATABASE MFS_Reporting;
GO
