CREATE DATABASE DemoVisualBasic;
GO
USE DemoVisualBasic;
GO

CREATE TABLE Customer (
  CustomerId INT IDENTITY PRIMARY KEY,
  Name NVARCHAR(200) NOT NULL
  );

CREATE TABLE Invoice (
  InvoiceId INT IDENTITY PRIMARY KEY,
  CustomerId INT NOT NULL FOREIGN KEY REFERENCES Customer(CustomerId),
  InvoiceNo NVARCHAR(50) NOT NULL,
  Amount DECIMAL(18, 2) NOT NULL,
  Currency CHAR(3) NOT NULL DEFAULT 'EUR',
  IssueDate DATE NOT NULL
  );

CREATE TABLE [Case] (
  CaseId INT IDENTITY PRIMARY KEY,
  InvoiceId INT NOT NULL FOREIGN KEY REFERENCES Invoice(InvoiceId),
  Status NVARCHAR(20) NOT NULL,          -- Draft/Checked/Released
  Note NVARCHAR(1000) NULL,
  UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
  );

CREATE TABLE AuditLog (
  AuditId BIGINT IDENTITY PRIMARY KEY,
  Entity NVARCHAR(50) NOT NULL,          -- Case/Invoice
  EntityId INT NOT NULL,
  Action NVARCHAR(50) NOT NULL,          -- Create/Update/StatusChange/Error
  Detail NVARCHAR(2000) NULL,
  UserName NVARCHAR(100) NULL,
  CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
  );

CREATE INDEX IX_Invoice_InvoiceNo ON Invoice(InvoiceNo);
CREATE INDEX IX_Case_Status ON [Case](Status);
GO

INSERT INTO Customer(Name) VALUES (N'ACME Gmbh'), (N'M¨¹ller Handel'), (N'Shanghai Export');
INSERT INTO Invoice(CustomerId, InvoiceNo, Amount, Currency, IssueDate) VALUES (1, 'INV-1001', 12000,'EUR', '2025-01-02'), (2, 'INV-1002', 5300,'EUR', '2025-02-15'), (3, 'INV-2001', 12000,'CNY', '2025-01-02');

INSERT INTO [Case](InvoiceId, Status, Note) VALUES (1, 'Draft', N'Initial review'),(2, 'Checked', N'OK'), (3, 'Released', N'Paid');
GO
