namespace TravelERP.Web.Models;

public class AppUser
{
    public int UserId { get; set; }
    public Guid PublicToken { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class Role
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Lead
{
    public int LeadId { get; set; }
    public Guid PublicToken { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime TravelDate { get; set; }
    public string LeavingFrom { get; set; } = string.Empty;
    public string TravelCity { get; set; } = string.Empty;
    public int Adults { get; set; }
    public int Children { get; set; }
    public int Infant { get; set; }
    public int NoOfDays { get; set; }
    public int AdvisorAssignedUserId { get; set; }
    public string HotelRecommended { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public int LeadStatusId { get; set; }
    public string LeadStatusName { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
}

public class LeadHistory
{
    public int LeadHistoryId { get; set; }
    public int LeadId { get; set; }
    public int? OldStatusId { get; set; }
    public int NewStatusId { get; set; }
    public DateTime FollowUpOn { get; set; }
    public string Note { get; set; } = string.Empty;
    public int ChangedByUserId { get; set; }
    public DateTime ChangedOn { get; set; }
}

public class LeadStatus
{
    public int LeadStatusId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}

public class Quotation
{
    public int QuotationId { get; set; }
    public Guid PublicToken { get; set; }
    public int LeadId { get; set; }
    public decimal TotalPrice { get; set; }
    public string OptionalServices { get; set; } = string.Empty;
    public string TermsAndConditions { get; set; } = string.Empty;
    public string PackageName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class QuotationFlight
{
    public int QuotationFlightId { get; set; }
    public int QuotationId { get; set; }
    public string Airline { get; set; } = string.Empty;
    public string FromCity { get; set; } = string.Empty;
    public string ToCity { get; set; } = string.Empty;
    public string Timing { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class QuotationHotel
{
    public int QuotationHotelId { get; set; }
    public int QuotationId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class QuotationItineraryDay
{
    public int QuotationItineraryId { get; set; }
    public int QuotationId { get; set; }
    public int DayNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class QuotationImage
{
    public int QuotationImageId { get; set; }
    public int QuotationId { get; set; }
    public int? QuotationItineraryId { get; set; }
    public int? QuotationHotelId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
}

public class Invoice
{
    public int InvoiceId { get; set; }
    public Guid PublicToken { get; set; }
    public int QuotationId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerMobile { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string PackageInfo { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public DateTime InvoiceDate { get; set; }
}

public class InvoicePayment
{
    public int InvoicePaymentId { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidOn { get; set; }
    public string Mode { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class WhatsAppMessageLog
{
    public int WhatsAppMessageLogId { get; set; }
    public string MessageType { get; set; } = string.Empty;
    public string RecipientMobile { get; set; } = string.Empty;
    public string MessageBody { get; set; } = string.Empty;
    public string ProviderMessageId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime SentOn { get; set; }
}
