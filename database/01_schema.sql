CREATE DATABASE TravelERP;
GO
USE TravelERP;
GO

CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    PublicToken UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(200) NOT NULL UNIQUE,
    Mobile NVARCHAR(20) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE UserRoles (
    UserRoleId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

CREATE TABLE Permissions (
    PermissionId INT IDENTITY(1,1) PRIMARY KEY,
    PermissionCode NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(250) NOT NULL
);

CREATE TABLE RolePermissions (
    RolePermissionId INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    PermissionId INT NOT NULL,
    CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES Permissions(PermissionId),
    CONSTRAINT UQ_RolePermission UNIQUE(RoleId, PermissionId)
);

CREATE TABLE LeadStatusMaster (
    LeadStatusId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    SortOrder INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy INT NOT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_LeadStatusMaster_User FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);

CREATE TABLE Leads (
    LeadId INT IDENTITY(1,1) PRIMARY KEY,
    PublicToken UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    Name NVARCHAR(150) NOT NULL,
    Mobile NVARCHAR(20) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    Destination NVARCHAR(200) NOT NULL,
    TravelDate DATE NOT NULL,
    LeavingFrom NVARCHAR(150) NOT NULL,
    TravelCity NVARCHAR(150) NOT NULL,
    Adults INT NOT NULL,
    Children INT NOT NULL,
    Infant INT NOT NULL,
    NoOfDays INT NOT NULL,
    AdvisorAssignedUserId INT NOT NULL,
    HotelRecommended NVARCHAR(250) NOT NULL,
    Remark NVARCHAR(500) NULL,
    LeadStatusId INT NOT NULL,
    CreatedByUserId INT NOT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Leads_Advisor FOREIGN KEY (AdvisorAssignedUserId) REFERENCES Users(UserId),
    CONSTRAINT FK_Leads_Status FOREIGN KEY (LeadStatusId) REFERENCES LeadStatusMaster(LeadStatusId),
    CONSTRAINT FK_Leads_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
);

CREATE TABLE LeadAssignments (
    LeadAssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    LeadId INT NOT NULL,
    AgentUserId INT NOT NULL,
    AssignedByUserId INT NOT NULL,
    AssignedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Note NVARCHAR(500) NULL,
    CONSTRAINT FK_LeadAssignments_Lead FOREIGN KEY (LeadId) REFERENCES Leads(LeadId),
    CONSTRAINT FK_LeadAssignments_Agent FOREIGN KEY (AgentUserId) REFERENCES Users(UserId),
    CONSTRAINT FK_LeadAssignments_AssignedBy FOREIGN KEY (AssignedByUserId) REFERENCES Users(UserId)
);

CREATE TABLE LeadHistory (
    LeadHistoryId INT IDENTITY(1,1) PRIMARY KEY,
    LeadId INT NOT NULL,
    OldStatusId INT NULL,
    NewStatusId INT NOT NULL,
    FollowUpOn DATETIME2 NULL,
    Note NVARCHAR(1000) NOT NULL,
    ChangedByUserId INT NOT NULL,
    ChangedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_LeadHistory_Lead FOREIGN KEY (LeadId) REFERENCES Leads(LeadId),
    CONSTRAINT FK_LeadHistory_NewStatus FOREIGN KEY (NewStatusId) REFERENCES LeadStatusMaster(LeadStatusId),
    CONSTRAINT FK_LeadHistory_OldStatus FOREIGN KEY (OldStatusId) REFERENCES LeadStatusMaster(LeadStatusId),
    CONSTRAINT FK_LeadHistory_ChangedBy FOREIGN KEY (ChangedByUserId) REFERENCES Users(UserId)
);

CREATE TABLE Quotations (
    QuotationId INT IDENTITY(1,1) PRIMARY KEY,
    PublicToken UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    LeadId INT NOT NULL,
    PackageName NVARCHAR(200) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    OptionalServices NVARCHAR(MAX) NULL,
    TermsAndConditions NVARCHAR(MAX) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedByUserId INT NOT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Quotations_Lead FOREIGN KEY (LeadId) REFERENCES Leads(LeadId),
    CONSTRAINT FK_Quotations_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
);

CREATE TABLE QuotationFlights (
    QuotationFlightId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL,
    Airline NVARCHAR(150) NOT NULL,
    FromCity NVARCHAR(120) NOT NULL,
    ToCity NVARCHAR(120) NOT NULL,
    Timing NVARCHAR(120) NOT NULL,
    Notes NVARCHAR(500) NULL,
    CONSTRAINT FK_QuotationFlights_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId)
);

CREATE TABLE QuotationHotels (
    QuotationHotelId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL,
    HotelName NVARCHAR(200) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    RoomType NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    CONSTRAINT FK_QuotationHotels_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId)
);

CREATE TABLE QuotationItinerary (
    QuotationItineraryId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL,
    DayNumber INT NOT NULL,
    Title NVARCHAR(250) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    CONSTRAINT FK_QuotationItinerary_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId),
    CONSTRAINT UQ_Quotation_Day UNIQUE (QuotationId, DayNumber)
);

CREATE TABLE QuotationImages (
    QuotationImageId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL,
    QuotationItineraryId INT NULL,
    QuotationHotelId INT NULL,
    ImagePath NVARCHAR(500) NOT NULL,
    CONSTRAINT FK_QuotationImages_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId),
    CONSTRAINT FK_QuotationImages_Itinerary FOREIGN KEY (QuotationItineraryId) REFERENCES QuotationItinerary(QuotationItineraryId),
    CONSTRAINT FK_QuotationImages_Hotel FOREIGN KEY (QuotationHotelId) REFERENCES QuotationHotels(QuotationHotelId)
);

CREATE TABLE QuotationInclusion (
    QuotationInclusionId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL,
    InclusionText NVARCHAR(500) NOT NULL,
    CONSTRAINT FK_QuotationInclusion_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId)
);

CREATE TABLE QuotationExclusion (
    QuotationExclusionId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL,
    ExclusionText NVARCHAR(500) NOT NULL,
    CONSTRAINT FK_QuotationExclusion_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId)
);

CREATE TABLE Invoices (
    InvoiceId INT IDENTITY(1,1) PRIMARY KEY,
    PublicToken UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    QuotationId INT NOT NULL,
    CustomerName NVARCHAR(150) NOT NULL,
    CustomerMobile NVARCHAR(20) NOT NULL,
    CustomerEmail NVARCHAR(200) NOT NULL,
    PackageInfo NVARCHAR(300) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    BalanceAmount AS (TotalAmount - PaidAmount),
    InvoiceDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedByUserId INT NOT NULL,
    CONSTRAINT FK_Invoices_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId),
    CONSTRAINT FK_Invoices_User FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
);

CREATE TABLE InvoicePayments (
    InvoicePaymentId INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaidOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Mode NVARCHAR(50) NOT NULL,
    Notes NVARCHAR(500) NULL,
    CreatedByUserId INT NOT NULL,
    CONSTRAINT FK_InvoicePayments_Invoice FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId),
    CONSTRAINT FK_InvoicePayments_User FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
);

CREATE TABLE PaymentTransactions (
    PaymentTransactionId INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceId INT NOT NULL,
    InvoicePaymentId INT NULL,
    GatewayName NVARCHAR(100) NOT NULL,
    GatewayReference NVARCHAR(200) NULL,
    RequestPayload NVARCHAR(MAX) NULL,
    ResponsePayload NVARCHAR(MAX) NULL,
    Status NVARCHAR(50) NOT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_PaymentTransactions_Invoice FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId),
    CONSTRAINT FK_PaymentTransactions_InvoicePayment FOREIGN KEY (InvoicePaymentId) REFERENCES InvoicePayments(InvoicePaymentId)
);

CREATE TABLE WhatsAppMessageLog (
    WhatsAppMessageLogId INT IDENTITY(1,1) PRIMARY KEY,
    LeadId INT NULL,
    QuotationId INT NULL,
    InvoiceId INT NULL,
    MessageType NVARCHAR(50) NOT NULL,
    RecipientMobile NVARCHAR(20) NOT NULL,
    MessageBody NVARCHAR(MAX) NOT NULL,
    ProviderMessageId NVARCHAR(200) NULL,
    Status NVARCHAR(50) NOT NULL,
    SentOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_WhatsApp_Lead FOREIGN KEY (LeadId) REFERENCES Leads(LeadId),
    CONSTRAINT FK_WhatsApp_Quotation FOREIGN KEY (QuotationId) REFERENCES Quotations(QuotationId),
    CONSTRAINT FK_WhatsApp_Invoice FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId)
);

CREATE INDEX IX_Leads_Status_TravelDate ON Leads(LeadStatusId, TravelDate);
CREATE INDEX IX_LeadHistory_Lead_ChangedOn ON LeadHistory(LeadId, ChangedOn DESC);
CREATE INDEX IX_Quotations_PublicToken ON Quotations(PublicToken);
CREATE INDEX IX_Invoices_PublicToken ON Invoices(PublicToken);
CREATE INDEX IX_InvoicePayments_Invoice_PaidOn ON InvoicePayments(InvoiceId, PaidOn DESC);
CREATE INDEX IX_WhatsAppMessageLog_Recipient_SentOn ON WhatsAppMessageLog(RecipientMobile, SentOn DESC);
GO
