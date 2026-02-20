using Microsoft.Data.SqlClient;
using TravelERP.Web.Models;
using TravelERP.Web.ViewModels;

namespace TravelERP.Web.Data.Repositories;

public interface IQuotationRepository
{
    int Create(QuotationBuilderVm vm, int createdByUserId);
    QuotationBuilderVm? GetByToken(Guid token);
}

public class QuotationRepository(ISqlConnectionFactory connectionFactory) : IQuotationRepository
{
    public int Create(QuotationBuilderVm vm, int createdByUserId)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            var quotationId = InsertQuotation(vm.Quotation, createdByUserId, connection, transaction);
            InsertFlights(quotationId, vm.Flights, connection, transaction);
            InsertHotels(quotationId, vm.Hotels, connection, transaction);
            InsertItinerary(quotationId, vm.ItineraryDays, connection, transaction);
            InsertStrings("QuotationInclusion", quotationId, "InclusionText", vm.Inclusions, connection, transaction);
            InsertStrings("QuotationExclusion", quotationId, "ExclusionText", vm.Exclusions, connection, transaction);
            transaction.Commit();
            return quotationId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public QuotationBuilderVm? GetByToken(Guid token)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        var vm = new QuotationBuilderVm();
        using var cmd = new SqlCommand(@"
SELECT q.*, l.Name, l.Mobile, l.Email, l.Destination
FROM Quotations q
JOIN Leads l ON l.LeadId=q.LeadId
WHERE q.PublicToken=@Token", connection);
        cmd.Parameters.AddWithValue("@Token", token);
        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;
        vm.Quotation = new Quotation
        {
            QuotationId = rd.GetInt32(rd.GetOrdinal("QuotationId")),
            PublicToken = rd.GetGuid(rd.GetOrdinal("PublicToken")),
            LeadId = rd.GetInt32(rd.GetOrdinal("LeadId")),
            TotalPrice = rd.GetDecimal(rd.GetOrdinal("TotalPrice")),
            OptionalServices = rd.GetString(rd.GetOrdinal("OptionalServices")),
            TermsAndConditions = rd.GetString(rd.GetOrdinal("TermsAndConditions")),
            PackageName = rd.GetString(rd.GetOrdinal("PackageName"))
        };
        vm.Lead = new Lead
        {
            Name = rd.GetString(rd.GetOrdinal("Name")),
            Mobile = rd.GetString(rd.GetOrdinal("Mobile")),
            Email = rd.GetString(rd.GetOrdinal("Email")),
            Destination = rd.GetString(rd.GetOrdinal("Destination"))
        };
        rd.Close();

        vm.Flights = GetList(connection, "SELECT * FROM QuotationFlights WHERE QuotationId=@QuotationId", r => new QuotationFlight
        {
            Airline = r.GetString(r.GetOrdinal("Airline")),
            FromCity = r.GetString(r.GetOrdinal("FromCity")),
            ToCity = r.GetString(r.GetOrdinal("ToCity")),
            Timing = r.GetString(r.GetOrdinal("Timing")),
            Notes = r.GetString(r.GetOrdinal("Notes"))
        }, vm.Quotation.QuotationId);

        vm.Hotels = GetList(connection, "SELECT * FROM QuotationHotels WHERE QuotationId=@QuotationId", r => new QuotationHotel
        {
            HotelName = r.GetString(r.GetOrdinal("HotelName")),
            Category = r.GetString(r.GetOrdinal("Category")),
            RoomType = r.GetString(r.GetOrdinal("RoomType")),
            Description = r.GetString(r.GetOrdinal("Description"))
        }, vm.Quotation.QuotationId);

        vm.ItineraryDays = GetList(connection, "SELECT * FROM QuotationItinerary WHERE QuotationId=@QuotationId ORDER BY DayNumber", r => new QuotationItineraryDay
        {
            DayNumber = r.GetInt32(r.GetOrdinal("DayNumber")),
            Title = r.GetString(r.GetOrdinal("Title")),
            Description = r.GetString(r.GetOrdinal("Description"))
        }, vm.Quotation.QuotationId);

        vm.Inclusions = GetStringList(connection, "SELECT InclusionText FROM QuotationInclusion WHERE QuotationId=@QuotationId", vm.Quotation.QuotationId);
        vm.Exclusions = GetStringList(connection, "SELECT ExclusionText FROM QuotationExclusion WHERE QuotationId=@QuotationId", vm.Quotation.QuotationId);
        return vm;
    }

    private static int InsertQuotation(Quotation quotation, int createdByUserId, SqlConnection con, SqlTransaction tx)
    {
        using var command = new SqlCommand("sp_Quotation_Create", con, tx) { CommandType = System.Data.CommandType.StoredProcedure };
        command.Parameters.AddWithValue("@LeadId", quotation.LeadId);
        command.Parameters.AddWithValue("@PackageName", quotation.PackageName);
        command.Parameters.AddWithValue("@TotalPrice", quotation.TotalPrice);
        command.Parameters.AddWithValue("@OptionalServices", quotation.OptionalServices);
        command.Parameters.AddWithValue("@TermsAndConditions", quotation.TermsAndConditions);
        command.Parameters.AddWithValue("@CreatedByUserId", createdByUserId);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void InsertFlights(int quotationId, IEnumerable<QuotationFlight> flights, SqlConnection con, SqlTransaction tx)
    {
        foreach (var f in flights)
        {
            using var cmd = new SqlCommand("INSERT INTO QuotationFlights (QuotationId,Airline,FromCity,ToCity,Timing,Notes) VALUES (@QuotationId,@Airline,@FromCity,@ToCity,@Timing,@Notes)", con, tx);
            cmd.Parameters.AddWithValue("@QuotationId", quotationId);
            cmd.Parameters.AddWithValue("@Airline", f.Airline);
            cmd.Parameters.AddWithValue("@FromCity", f.FromCity);
            cmd.Parameters.AddWithValue("@ToCity", f.ToCity);
            cmd.Parameters.AddWithValue("@Timing", f.Timing);
            cmd.Parameters.AddWithValue("@Notes", f.Notes);
            cmd.ExecuteNonQuery();
        }
    }

    private static void InsertHotels(int quotationId, IEnumerable<QuotationHotel> hotels, SqlConnection con, SqlTransaction tx)
    {
        foreach (var h in hotels)
        {
            using var cmd = new SqlCommand("INSERT INTO QuotationHotels (QuotationId,HotelName,Category,RoomType,Description) VALUES (@QuotationId,@HotelName,@Category,@RoomType,@Description)", con, tx);
            cmd.Parameters.AddWithValue("@QuotationId", quotationId);
            cmd.Parameters.AddWithValue("@HotelName", h.HotelName);
            cmd.Parameters.AddWithValue("@Category", h.Category);
            cmd.Parameters.AddWithValue("@RoomType", h.RoomType);
            cmd.Parameters.AddWithValue("@Description", h.Description);
            cmd.ExecuteNonQuery();
        }
    }

    private static void InsertItinerary(int quotationId, IEnumerable<QuotationItineraryDay> itinerary, SqlConnection con, SqlTransaction tx)
    {
        foreach (var day in itinerary)
        {
            using var cmd = new SqlCommand("INSERT INTO QuotationItinerary (QuotationId,DayNumber,Title,Description) VALUES (@QuotationId,@DayNumber,@Title,@Description)", con, tx);
            cmd.Parameters.AddWithValue("@QuotationId", quotationId);
            cmd.Parameters.AddWithValue("@DayNumber", day.DayNumber);
            cmd.Parameters.AddWithValue("@Title", day.Title);
            cmd.Parameters.AddWithValue("@Description", day.Description);
            cmd.ExecuteNonQuery();
        }
    }

    private static void InsertStrings(string tableName, int quotationId, string column, IEnumerable<string> values, SqlConnection con, SqlTransaction tx)
    {
        foreach (var v in values)
        {
            using var cmd = new SqlCommand($"INSERT INTO {tableName} (QuotationId,{column}) VALUES (@QuotationId,@Value)", con, tx);
            cmd.Parameters.AddWithValue("@QuotationId", quotationId);
            cmd.Parameters.AddWithValue("@Value", v);
            cmd.ExecuteNonQuery();
        }
    }

    private static List<T> GetList<T>(SqlConnection con, string sql, Func<SqlDataReader, T> map, int quotationId)
    {
        var list = new List<T>();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@QuotationId", quotationId);
        using var rd = cmd.ExecuteReader();
        while (rd.Read()) list.Add(map(rd));
        return list;
    }

    private static List<string> GetStringList(SqlConnection con, string sql, int quotationId)
    {
        var list = new List<string>();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@QuotationId", quotationId);
        using var rd = cmd.ExecuteReader();
        while (rd.Read()) list.Add(rd.GetString(0));
        return list;
    }
}
