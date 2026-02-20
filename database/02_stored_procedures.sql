USE TravelERP;
GO

CREATE OR ALTER PROCEDURE sp_Lead_Create
    @Name NVARCHAR(150), @Mobile NVARCHAR(20), @Email NVARCHAR(200),
    @Destination NVARCHAR(200), @TravelDate DATE, @LeavingFrom NVARCHAR(150),
    @TravelCity NVARCHAR(150), @Adults INT, @Children INT, @Infant INT, @NoOfDays INT,
    @AdvisorAssignedUserId INT, @HotelRecommended NVARCHAR(250), @Remark NVARCHAR(500),
    @LeadStatusId INT, @CreatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Leads (Name,Mobile,Email,Destination,TravelDate,LeavingFrom,TravelCity,Adults,Children,Infant,NoOfDays,AdvisorAssignedUserId,HotelRecommended,Remark,LeadStatusId,CreatedByUserId)
    VALUES (@Name,@Mobile,@Email,@Destination,@TravelDate,@LeavingFrom,@TravelCity,@Adults,@Children,@Infant,@NoOfDays,@AdvisorAssignedUserId,@HotelRecommended,@Remark,@LeadStatusId,@CreatedBy);

    DECLARE @LeadId INT = SCOPE_IDENTITY();
    INSERT INTO LeadHistory (LeadId,OldStatusId,NewStatusId,FollowUpOn,Note,ChangedByUserId)
    VALUES (@LeadId,NULL,@LeadStatusId,NULL,N'Lead created',@CreatedBy);

    SELECT @LeadId;
END;
GO

CREATE OR ALTER PROCEDURE sp_Lead_GetAll
    @AssignedUserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.LeadId, l.PublicToken, l.Name, l.Mobile, l.Email, l.Destination, l.TravelDate, s.Name AS LeadStatusName
    FROM Leads l
    JOIN LeadStatusMaster s ON s.LeadStatusId=l.LeadStatusId
    WHERE (@AssignedUserId IS NULL OR l.AdvisorAssignedUserId=@AssignedUserId)
    ORDER BY l.CreatedOn DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_Lead_Assign
    @LeadId INT, @AgentUserId INT, @AssignedBy INT, @Note NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Leads SET AdvisorAssignedUserId=@AgentUserId WHERE LeadId=@LeadId;
    INSERT INTO LeadAssignments (LeadId,AgentUserId,AssignedByUserId,Note)
    VALUES (@LeadId,@AgentUserId,@AssignedBy,@Note);
    INSERT INTO LeadHistory (LeadId,OldStatusId,NewStatusId,FollowUpOn,Note,ChangedByUserId)
    SELECT l.LeadId, l.LeadStatusId, l.LeadStatusId, NULL, CONCAT('Lead assigned. ', @Note), @AssignedBy
    FROM Leads l WHERE l.LeadId=@LeadId;
END;
GO

CREATE OR ALTER PROCEDURE sp_Lead_AddHistory
    @LeadId INT, @OldStatusId INT = NULL, @NewStatusId INT, @FollowUpOn DATETIME2 = NULL,
    @Note NVARCHAR(1000), @ChangedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Leads SET LeadStatusId=@NewStatusId WHERE LeadId=@LeadId;
    INSERT INTO LeadHistory (LeadId,OldStatusId,NewStatusId,FollowUpOn,Note,ChangedByUserId)
    VALUES (@LeadId,@OldStatusId,@NewStatusId,@FollowUpOn,@Note,@ChangedByUserId);
END;
GO

CREATE OR ALTER PROCEDURE sp_LeadStatus_Create
    @Name NVARCHAR(50), @SortOrder INT, @CreatedBy INT
AS
BEGIN
    INSERT INTO LeadStatusMaster(Name,SortOrder,CreatedBy) VALUES(@Name,@SortOrder,@CreatedBy);
END;
GO

CREATE OR ALTER PROCEDURE sp_Quotation_Create
    @LeadId INT, @PackageName NVARCHAR(200), @TotalPrice DECIMAL(18,2),
    @OptionalServices NVARCHAR(MAX), @TermsAndConditions NVARCHAR(MAX), @CreatedByUserId INT
AS
BEGIN
    INSERT INTO Quotations (LeadId,PackageName,TotalPrice,OptionalServices,TermsAndConditions,CreatedByUserId)
    VALUES (@LeadId,@PackageName,@TotalPrice,@OptionalServices,@TermsAndConditions,@CreatedByUserId);

    DECLARE @QuotationId INT = SCOPE_IDENTITY();
    UPDATE Leads SET LeadStatusId = (SELECT TOP 1 LeadStatusId FROM LeadStatusMaster WHERE Name='Converted') WHERE LeadId=@LeadId;
    SELECT @QuotationId;
END;
GO

CREATE OR ALTER PROCEDURE sp_Invoice_CreateFromQuotation
    @QuotationId INT, @TotalAmount DECIMAL(18,2), @CreatedBy INT
AS
BEGIN
    INSERT INTO Invoices (QuotationId,CustomerName,CustomerMobile,CustomerEmail,PackageInfo,TotalAmount,CreatedByUserId)
    SELECT q.QuotationId, l.Name, l.Mobile, l.Email, q.PackageName, @TotalAmount, @CreatedBy
    FROM Quotations q JOIN Leads l ON l.LeadId=q.LeadId
    WHERE q.QuotationId=@QuotationId;

    SELECT SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE sp_Invoice_AddPayment
    @InvoiceId INT, @Amount DECIMAL(18,2), @Mode NVARCHAR(50), @Notes NVARCHAR(500), @CreatedBy INT
AS
BEGIN
    INSERT INTO InvoicePayments (InvoiceId,Amount,Mode,Notes,CreatedByUserId)
    VALUES (@InvoiceId,@Amount,@Mode,@Notes,@CreatedBy);
    UPDATE Invoices SET PaidAmount = PaidAmount + @Amount WHERE InvoiceId=@InvoiceId;
END;
GO

CREATE OR ALTER PROCEDURE sp_Dashboard_Admin
AS
BEGIN
    SELECT
        (SELECT COUNT(1) FROM Leads) AS TotalLeads,
        (SELECT COUNT(1) FROM Leads WHERE CAST(CreatedOn AS DATE)=CAST(GETDATE() AS DATE)) AS LeadsToday,
        (SELECT COUNT(1) FROM Leads l JOIN LeadStatusMaster s ON s.LeadStatusId=l.LeadStatusId WHERE s.Name='Converted') AS ConvertedLeads,
        (SELECT ISNULL(SUM(PaidAmount),0) FROM Invoices) AS TotalRevenue,
        (SELECT ISNULL(SUM(BalanceAmount),0) FROM Invoices) AS PendingPayments;

    SELECT u.FullName,
        COUNT(DISTINCT l.LeadId) AS Assigned,
        SUM(CASE WHEN s.Name='Converted' THEN 1 ELSE 0 END) AS Converted
    FROM Users u
    JOIN Leads l ON l.AdvisorAssignedUserId=u.UserId
    JOIN LeadStatusMaster s ON s.LeadStatusId=l.LeadStatusId
    GROUP BY u.FullName;
END;
GO

CREATE OR ALTER PROCEDURE sp_Dashboard_Agent @UserId INT
AS
BEGIN
    SELECT
        (SELECT COUNT(1) FROM Leads WHERE AdvisorAssignedUserId=@UserId) AS MyLeads,
        (SELECT COUNT(1) FROM LeadHistory WHERE ChangedByUserId=@UserId AND CAST(FollowUpOn AS DATE)=CAST(GETDATE() AS DATE)) AS FollowUpsToday,
        (SELECT COUNT(1) FROM Leads l JOIN LeadStatusMaster s ON s.LeadStatusId=l.LeadStatusId WHERE l.AdvisorAssignedUserId=@UserId AND s.Name='Converted') AS ConvertedLeads;
END;
GO

CREATE OR ALTER PROCEDURE sp_Dashboard_Accounts
AS
BEGIN
    SELECT
        (SELECT ISNULL(SUM(BalanceAmount),0) FROM Invoices) AS PendingPayments,
        (SELECT ISNULL(SUM(Amount),0) FROM InvoicePayments WHERE CAST(PaidOn AS DATE)=CAST(GETDATE() AS DATE)) AS PaidToday,
        (SELECT ISNULL(SUM(Amount),0) FROM InvoicePayments WHERE YEAR(PaidOn)=YEAR(GETDATE()) AND MONTH(PaidOn)=MONTH(GETDATE())) AS MonthlyRevenue;
END;
GO
