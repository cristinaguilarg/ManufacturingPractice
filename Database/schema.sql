CREATE DATABASE ManufacturingDB;
GO

USE ManufacturingDB;
GO

CREATE TABLE Customer (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(50) NOT NULL,
    CustomerCode VARCHAR(10) NOT NULL UNIQUE,
    Enabled BIT NOT NULL DEFAULT 1,
    Updated DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedBy VARCHAR(50) NOT NULL
);
GO

CREATE TABLE RawMaterial (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PartNumber VARCHAR(30) NOT NULL UNIQUE,
    Description VARCHAR(100) NOT NULL,
    OnHandQty DECIMAL(10,2) NOT NULL CHECK (OnHandQty >= 0),
    UnitOfMeasure VARCHAR(5) NOT NULL CHECK (UnitOfMeasure IN ('EA', 'KG', 'M')),
    Enabled BIT NOT NULL DEFAULT 1,
    Updated DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedBy VARCHAR(50) NOT NULL
);
GO

CREATE TABLE WIP (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SerialNumber VARCHAR(30) NOT NULL UNIQUE,
    WorkOrder VARCHAR(20) NOT NULL,
    CustomerId INT NOT NULL,
    PartNumber VARCHAR(30) NOT NULL,
    Operation VARCHAR(20) NOT NULL CHECK (Operation IN ('Assembly', 'Test', 'Packing')),
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('In Process', 'On Hold', 'Completed')),
    Enabled BIT NOT NULL DEFAULT 1,
    Updated DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedBy VARCHAR(50) NOT NULL,
    CONSTRAINT FK_WIP_Customer FOREIGN KEY (CustomerId) REFERENCES Customer(Id)
);
GO

CREATE TABLE WipRawMaterial (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    WipId INT NOT NULL,
    RawMaterialId INT NOT NULL,
    QuantityUsed DECIMAL(10,2) NOT NULL CHECK (QuantityUsed > 0),
    Enabled BIT NOT NULL DEFAULT 1,
    Updated DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedBy VARCHAR(50) NOT NULL,
    CONSTRAINT FK_WipRawMaterial_WIP FOREIGN KEY (WipId) REFERENCES WIP(Id),
    CONSTRAINT FK_WipRawMaterial_RawMaterial FOREIGN KEY (RawMaterialId) REFERENCES RawMaterial(Id)
);
GO

-- Seed Data
INSERT INTO Customer (Name, CustomerCode, UpdatedBy) VALUES 
('Aerospace Systems Corp', 'CUST-001', 'SystemSeed'),
('Global Motors Inc', 'CUST-002', 'SystemSeed');

INSERT INTO RawMaterial (PartNumber, Description, OnHandQty, UnitOfMeasure, UpdatedBy) VALUES 
('RM-1001', 'Aluminum Sheet 2mm', 500.00, 'KG', 'SystemSeed'),
('RM-1002', 'Copper Wire 14AWG', 1200.50, 'M', 'SystemSeed'),
('RM-1003', 'Microcontroller Unit', 150.00, 'EA', 'SystemSeed');
GO