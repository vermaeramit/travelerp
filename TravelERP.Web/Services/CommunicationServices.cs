using Microsoft.Data.SqlClient;

namespace TravelERP.Web.Services;

public interface IWhatsAppService
{
    void LogQuoteLink(int quotationId, string mobile, string url, string status, string providerMessageId = "");
    void LogInvoiceLink(int invoiceId, string mobile, string url, string status, string providerMessageId = "");
    void LogPaymentReminder(int invoiceId, string mobile, string message, string status, string providerMessageId = "");
}

public class WhatsAppService(TravelERP.Web.Data.Repositories.ISqlConnectionFactory connectionFactory) : IWhatsAppService
{
    public void LogQuoteLink(int quotationId, string mobile, string url, string status, string providerMessageId = "")
        => Insert(null, quotationId, null, "QuoteLink", mobile, url, providerMessageId, status);

    public void LogInvoiceLink(int invoiceId, string mobile, string url, string status, string providerMessageId = "")
        => Insert(null, null, invoiceId, "InvoiceLink", mobile, url, providerMessageId, status);

    public void LogPaymentReminder(int invoiceId, string mobile, string message, string status, string providerMessageId = "")
        => Insert(null, null, invoiceId, "PaymentReminder", mobile, message, providerMessageId, status);

    private void Insert(int? leadId, int? quotationId, int? invoiceId, string type, string mobile, string message, string providerMessageId, string status)
    {
        using var con = connectionFactory.Create();
        con.Open();
        using var cmd = new SqlCommand(@"INSERT INTO WhatsAppMessageLog (LeadId,QuotationId,InvoiceId,MessageType,RecipientMobile,MessageBody,ProviderMessageId,Status)
VALUES (@LeadId,@QuotationId,@InvoiceId,@Type,@Mobile,@Message,@ProviderMessageId,@Status)", con);
        cmd.Parameters.AddWithValue("@LeadId", (object?)leadId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@QuotationId", (object?)quotationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@InvoiceId", (object?)invoiceId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Type", type);
        cmd.Parameters.AddWithValue("@Mobile", mobile);
        cmd.Parameters.AddWithValue("@Message", message);
        cmd.Parameters.AddWithValue("@ProviderMessageId", providerMessageId);
        cmd.Parameters.AddWithValue("@Status", status);
        cmd.ExecuteNonQuery();
    }
}

public interface IPdfService
{
    byte[] GenerateQuotationPdf(Guid quotationToken);
    byte[] GenerateInvoicePdf(Guid invoiceToken);
}

public class PdfService : IPdfService
{
    public byte[] GenerateQuotationPdf(Guid quotationToken) => System.Text.Encoding.UTF8.GetBytes($"PDF placeholder for quotation {quotationToken}");
    public byte[] GenerateInvoicePdf(Guid invoiceToken) => System.Text.Encoding.UTF8.GetBytes($"PDF placeholder for invoice {invoiceToken}");
}
