using Microsoft.Data.SqlClient;
using TravelERP.Web.Models;
using TravelERP.Web.ViewModels;

namespace TravelERP.Web.Data.Repositories;

public interface IInvoiceRepository
{
    int CreateFromQuotation(int quotationId, decimal totalAmount, int createdBy);
    InvoiceVm? GetByToken(Guid token);
    void AddPayment(int invoiceId, decimal amount, string mode, string notes, int createdBy);
}

public class InvoiceRepository(ISqlConnectionFactory connectionFactory) : IInvoiceRepository
{
    public int CreateFromQuotation(int quotationId, decimal totalAmount, int createdBy)
    {
        using var con = connectionFactory.Create();
        con.Open();
        using var cmd = new SqlCommand("sp_Invoice_CreateFromQuotation", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@QuotationId", quotationId);
        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public InvoiceVm? GetByToken(Guid token)
    {
        using var con = connectionFactory.Create();
        con.Open();
        using var cmd = new SqlCommand("SELECT TOP 1 * FROM Invoices WHERE PublicToken=@Token", con);
        cmd.Parameters.AddWithValue("@Token", token);
        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;
        var vm = new InvoiceVm
        {
            Invoice = new Invoice
            {
                InvoiceId = rd.GetInt32(rd.GetOrdinal("InvoiceId")),
                PublicToken = rd.GetGuid(rd.GetOrdinal("PublicToken")),
                QuotationId = rd.GetInt32(rd.GetOrdinal("QuotationId")),
                CustomerName = rd.GetString(rd.GetOrdinal("CustomerName")),
                CustomerMobile = rd.GetString(rd.GetOrdinal("CustomerMobile")),
                CustomerEmail = rd.GetString(rd.GetOrdinal("CustomerEmail")),
                PackageInfo = rd.GetString(rd.GetOrdinal("PackageInfo")),
                TotalAmount = rd.GetDecimal(rd.GetOrdinal("TotalAmount")),
                PaidAmount = rd.GetDecimal(rd.GetOrdinal("PaidAmount")),
                BalanceAmount = rd.GetDecimal(rd.GetOrdinal("BalanceAmount")),
                InvoiceDate = rd.GetDateTime(rd.GetOrdinal("InvoiceDate"))
            }
        };
        rd.Close();
        using var payCmd = new SqlCommand("SELECT * FROM InvoicePayments WHERE InvoiceId=@InvoiceId ORDER BY PaidOn DESC", con);
        payCmd.Parameters.AddWithValue("@InvoiceId", vm.Invoice.InvoiceId);
        using var payRd = payCmd.ExecuteReader();
        while (payRd.Read())
        {
            vm.Payments.Add(new InvoicePayment
            {
                InvoicePaymentId = payRd.GetInt32(payRd.GetOrdinal("InvoicePaymentId")),
                InvoiceId = vm.Invoice.InvoiceId,
                Amount = payRd.GetDecimal(payRd.GetOrdinal("Amount")),
                PaidOn = payRd.GetDateTime(payRd.GetOrdinal("PaidOn")),
                Mode = payRd.GetString(payRd.GetOrdinal("Mode")),
                Notes = payRd.GetString(payRd.GetOrdinal("Notes"))
            });
        }

        return vm;
    }

    public void AddPayment(int invoiceId, decimal amount, string mode, string notes, int createdBy)
    {
        using var con = connectionFactory.Create();
        con.Open();
        using var cmd = new SqlCommand("sp_Invoice_AddPayment", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
        cmd.Parameters.AddWithValue("@Amount", amount);
        cmd.Parameters.AddWithValue("@Mode", mode);
        cmd.Parameters.AddWithValue("@Notes", notes);
        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
        cmd.ExecuteNonQuery();
    }
}
