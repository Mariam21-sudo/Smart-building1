-- Smart Building Management System - database schema
-- Documentation only. This script mirrors the database created by the
-- InitialCreate migration. It is NOT run by the application.
-- Tables: Buildings, DeviceTypes, Roles, Floors, Rooms, Devices,
-- DeviceReadings, Schedules, Alerts, AuditLogs, AutomationRules,
-- Users, Reports (P5), Predictions (P5), BuildingScores (P5).

CREATE TABLE Buildings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL,
    Address NVARCHAR(MAX) NOT NULL
);

CREATE TABLE DeviceTypes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL,
    Category NVARCHAR(MAX) NOT NULL
);

CREATE TABLE Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL
);

CREATE TABLE Floors (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BuildingId INT NOT NULL,
    Name NVARCHAR(MAX) NOT NULL,
    Level INT NOT NULL,
    CONSTRAINT FK_Floors_Buildings_BuildingId
        FOREIGN KEY (BuildingId) REFERENCES Buildings(Id) ON DELETE CASCADE
);

CREATE TABLE Rooms (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FloorId INT NOT NULL,
    Name NVARCHAR(MAX) NOT NULL,
    Type NVARCHAR(MAX) NOT NULL,
    Capacity INT NOT NULL,
    CONSTRAINT FK_Rooms_Floors_FloorId
        FOREIGN KEY (FloorId) REFERENCES Floors(Id) ON DELETE CASCADE
);

CREATE TABLE Devices (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoomId INT NOT NULL,
    TypeId INT NOT NULL,
    Vendor NVARCHAR(MAX) NOT NULL,
    Serial NVARCHAR(MAX) NOT NULL,
    Status NVARCHAR(MAX) NOT NULL,
    CONSTRAINT FK_Devices_Rooms_RoomId
        FOREIGN KEY (RoomId) REFERENCES Rooms(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Devices_DeviceTypes_TypeId
        FOREIGN KEY (TypeId) REFERENCES DeviceTypes(Id) ON DELETE CASCADE
);

CREATE TABLE DeviceReadings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DeviceId INT NOT NULL,
    Ts DATETIME2 NOT NULL,
    Value DECIMAL(18,2) NOT NULL,
    Unit NVARCHAR(MAX) NOT NULL,
    CONSTRAINT FK_DeviceReadings_Devices_DeviceId
        FOREIGN KEY (DeviceId) REFERENCES Devices(Id) ON DELETE CASCADE
);

CREATE TABLE Schedules (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DeviceId INT NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    Days NVARCHAR(MAX) NOT NULL,
    CONSTRAINT FK_Schedules_Devices_DeviceId
        FOREIGN KEY (DeviceId) REFERENCES Devices(Id) ON DELETE CASCADE
);

CREATE TABLE Alerts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DeviceId INT NOT NULL,
    Severity NVARCHAR(MAX) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    Status NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_Alerts_Devices_DeviceId
        FOREIGN KEY (DeviceId) REFERENCES Devices(Id) ON DELETE CASCADE
);

CREATE TABLE AutomationRules (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoomId INT NOT NULL,
    Condition NVARCHAR(MAX) NOT NULL,
    Threshold DECIMAL(18,2) NOT NULL,
    Action NVARCHAR(MAX) NOT NULL,
    Enabled BIT NOT NULL,
    CONSTRAINT FK_AutomationRules_Rooms_RoomId
        FOREIGN KEY (RoomId) REFERENCES Rooms(Id) ON DELETE CASCADE
);

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL,
    Email NVARCHAR(450) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT FK_Users_Roles_RoleId
        FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);

CREATE TABLE AuditLogs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    DeviceId INT NOT NULL,
    Action NVARCHAR(MAX) NOT NULL,
    Ts DATETIME2 NOT NULL,
    CONSTRAINT FK_AuditLogs_Users_UserId
        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_AuditLogs_Devices_DeviceId
        FOREIGN KEY (DeviceId) REFERENCES Devices(Id)
);

-- Analytics tables (P5)

CREATE TABLE Reports (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BuildingId INT NOT NULL,
    Period DATETIME2 NOT NULL,
    TotalKwh DECIMAL(18,2) NOT NULL,
    SavedKwh DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Reports_Buildings_BuildingId
        FOREIGN KEY (BuildingId) REFERENCES Buildings(Id) ON DELETE CASCADE
);

CREATE TABLE Predictions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BuildingId INT NOT NULL,
    Period DATETIME2 NOT NULL,
    PredictedKwh DECIMAL(18,2) NOT NULL,
    ActualKwh DECIMAL(18,2) NULL,
    Method NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_Predictions_Buildings_BuildingId
        FOREIGN KEY (BuildingId) REFERENCES Buildings(Id) ON DELETE CASCADE
);

CREATE TABLE BuildingScores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BuildingId INT NOT NULL,
    Period DATETIME2 NOT NULL,
    Score DECIMAL(5,2) NOT NULL,
    ConsumptionPts DECIMAL(5,2) NOT NULL,
    UptimePts DECIMAL(5,2) NOT NULL,
    AlertsPts DECIMAL(5,2) NOT NULL,
    CONSTRAINT FK_BuildingScores_Buildings_BuildingId
        FOREIGN KEY (BuildingId) REFERENCES Buildings(Id) ON DELETE CASCADE
);

-- Indexes
CREATE UNIQUE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_RoleId ON Users(RoleId);
CREATE INDEX IX_Floors_BuildingId ON Floors(BuildingId);
CREATE INDEX IX_Rooms_FloorId ON Rooms(FloorId);
CREATE INDEX IX_Devices_RoomId ON Devices(RoomId);
CREATE INDEX IX_Devices_TypeId ON Devices(TypeId);
CREATE INDEX IX_DeviceReadings_DeviceId ON DeviceReadings(DeviceId);
CREATE INDEX IX_Schedules_DeviceId ON Schedules(DeviceId);
CREATE INDEX IX_Alerts_DeviceId ON Alerts(DeviceId);
CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
CREATE INDEX IX_AuditLogs_DeviceId ON AuditLogs(DeviceId);
CREATE INDEX IX_AutomationRules_RoomId ON AutomationRules(RoomId);
CREATE INDEX IX_Reports_BuildingId ON Reports(BuildingId);
CREATE INDEX IX_Predictions_BuildingId ON Predictions(BuildingId);
CREATE INDEX IX_BuildingScores_BuildingId ON BuildingScores(BuildingId);