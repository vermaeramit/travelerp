using TravelERP.Web.Models;

namespace TravelERP.Web.ViewModels;

public class LeadFormVm
{
    public Lead Lead { get; set; } = new();
    public List<LeadStatus> Statuses { get; set; } = [];
    public List<AppUser> Advisors { get; set; } = [];
}

public class QuotationBuilderVm
{
    public Quotation Quotation { get; set; } = new();
    public Lead Lead { get; set; } = new();
    public List<QuotationFlight> Flights { get; set; } = [];
    public List<QuotationHotel> Hotels { get; set; } = [];
    public List<QuotationItineraryDay> ItineraryDays { get; set; } = [];
    public List<string> Inclusions { get; set; } = [];
    public List<string> Exclusions { get; set; } = [];
}

public class InvoiceVm
{
    public Invoice Invoice { get; set; } = new();
    public List<InvoicePayment> Payments { get; set; } = [];
}

public class DashboardVm
{
    public int TotalLeads { get; set; }
    public int LeadsToday { get; set; }
    public int ConvertedLeads { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal PendingPayments { get; set; }
    public decimal PaidToday { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public List<(string AgentName, int Assigned, int Converted)> AgentPerformance { get; set; } = [];
    public int MyLeads { get; set; }
    public int MyFollowUpsToday { get; set; }
}
