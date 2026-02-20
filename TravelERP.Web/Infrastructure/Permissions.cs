namespace TravelERP.Web.Infrastructure;

public static class Permissions
{
    public const string ManageLeadStatus = "leadstatus.manage";
    public const string ManageLeads = "leads.manage";
    public const string AssignLeads = "leads.assign";
    public const string BuildQuotation = "quotation.build";
    public const string CreateInvoice = "invoice.create";
    public const string ManagePayments = "invoice.payment.manage";
    public const string ViewAdminDashboard = "dashboard.admin";
    public const string ViewAgentDashboard = "dashboard.agent";
    public const string ViewAccountsDashboard = "dashboard.accounts";
}
