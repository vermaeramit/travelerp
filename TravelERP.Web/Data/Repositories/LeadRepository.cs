using Microsoft.Data.SqlClient;
using TravelERP.Web.Models;

namespace TravelERP.Web.Data.Repositories;

public interface ILeadRepository
{
    IEnumerable<Lead> GetLeads(int? assignedUserId = null);
    Lead? GetByToken(Guid publicToken);
    IEnumerable<LeadStatus> GetStatuses();
    IEnumerable<AppUser> GetAdvisors();
    int CreateLead(Lead lead, int createdBy);
    void AssignLead(int leadId, int agentUserId, int byUserId, string note);
    void AddHistory(LeadHistory history);
    void CreateStatus(string name, int sortOrder, int byUserId);
}

public class LeadRepository(ISqlConnectionFactory connectionFactory) : ILeadRepository
{
    public IEnumerable<Lead> GetLeads(int? assignedUserId = null)
    {
        var list = new List<Lead>();
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand("sp_Lead_GetAll", connection) { CommandType = System.Data.CommandType.StoredProcedure };
        command.Parameters.AddWithValue("@AssignedUserId", (object?)assignedUserId ?? DBNull.Value);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Lead
            {
                LeadId = reader.GetInt32(reader.GetOrdinal("LeadId")),
                PublicToken = reader.GetGuid(reader.GetOrdinal("PublicToken")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Mobile = reader.GetString(reader.GetOrdinal("Mobile")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Destination = reader.GetString(reader.GetOrdinal("Destination")),
                TravelDate = reader.GetDateTime(reader.GetOrdinal("TravelDate")),
                LeadStatusName = reader.GetString(reader.GetOrdinal("LeadStatusName"))
            });
        }

        return list;
    }

    public Lead? GetByToken(Guid publicToken)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand("SELECT TOP 1 * FROM Leads WHERE PublicToken=@PublicToken", connection);
        command.Parameters.AddWithValue("@PublicToken", publicToken);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new Lead
        {
            LeadId = reader.GetInt32(reader.GetOrdinal("LeadId")),
            PublicToken = reader.GetGuid(reader.GetOrdinal("PublicToken")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Mobile = reader.GetString(reader.GetOrdinal("Mobile")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            Destination = reader.GetString(reader.GetOrdinal("Destination")),
            TravelDate = reader.GetDateTime(reader.GetOrdinal("TravelDate")),
            LeavingFrom = reader.GetString(reader.GetOrdinal("LeavingFrom")),
            TravelCity = reader.GetString(reader.GetOrdinal("TravelCity")),
            Adults = reader.GetInt32(reader.GetOrdinal("Adults")),
            Children = reader.GetInt32(reader.GetOrdinal("Children")),
            Infant = reader.GetInt32(reader.GetOrdinal("Infant")),
            NoOfDays = reader.GetInt32(reader.GetOrdinal("NoOfDays")),
            AdvisorAssignedUserId = reader.GetInt32(reader.GetOrdinal("AdvisorAssignedUserId")),
            HotelRecommended = reader.GetString(reader.GetOrdinal("HotelRecommended")),
            Remark = reader.GetString(reader.GetOrdinal("Remark")),
            LeadStatusId = reader.GetInt32(reader.GetOrdinal("LeadStatusId"))
        };
    }

    public IEnumerable<LeadStatus> GetStatuses()
    {
        var list = new List<LeadStatus>();
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand("SELECT LeadStatusId, Name, IsActive, SortOrder FROM LeadStatusMaster WHERE IsActive=1 ORDER BY SortOrder", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new LeadStatus
            {
                LeadStatusId = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsActive = reader.GetBoolean(2),
                SortOrder = reader.GetInt32(3)
            });
        }

        return list;
    }

    public IEnumerable<AppUser> GetAdvisors()
    {
        var list = new List<AppUser>();
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand(@"
SELECT DISTINCT u.UserId, u.FullName
FROM Users u
JOIN UserRoles ur ON ur.UserId=u.UserId
JOIN Roles r ON r.RoleId=ur.RoleId
WHERE r.Name='Agent' AND u.IsActive=1 AND ur.IsActive=1", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new AppUser { UserId = reader.GetInt32(0), FullName = reader.GetString(1) });
        }

        return list;
    }

    public int CreateLead(Lead lead, int createdBy)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand("sp_Lead_Create", connection) { CommandType = System.Data.CommandType.StoredProcedure };
        command.Parameters.AddWithValue("@Name", lead.Name);
        command.Parameters.AddWithValue("@Mobile", lead.Mobile);
        command.Parameters.AddWithValue("@Email", lead.Email);
        command.Parameters.AddWithValue("@Destination", lead.Destination);
        command.Parameters.AddWithValue("@TravelDate", lead.TravelDate);
        command.Parameters.AddWithValue("@LeavingFrom", lead.LeavingFrom);
        command.Parameters.AddWithValue("@TravelCity", lead.TravelCity);
        command.Parameters.AddWithValue("@Adults", lead.Adults);
        command.Parameters.AddWithValue("@Children", lead.Children);
        command.Parameters.AddWithValue("@Infant", lead.Infant);
        command.Parameters.AddWithValue("@NoOfDays", lead.NoOfDays);
        command.Parameters.AddWithValue("@AdvisorAssignedUserId", lead.AdvisorAssignedUserId);
        command.Parameters.AddWithValue("@HotelRecommended", lead.HotelRecommended);
        command.Parameters.AddWithValue("@Remark", lead.Remark);
        command.Parameters.AddWithValue("@LeadStatusId", lead.LeadStatusId);
        command.Parameters.AddWithValue("@CreatedBy", createdBy);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void AssignLead(int leadId, int agentUserId, int byUserId, string note)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand("sp_Lead_Assign", connection) { CommandType = System.Data.CommandType.StoredProcedure };
        command.Parameters.AddWithValue("@LeadId", leadId);
        command.Parameters.AddWithValue("@AgentUserId", agentUserId);
        command.Parameters.AddWithValue("@AssignedBy", byUserId);
        command.Parameters.AddWithValue("@Note", note);
        command.ExecuteNonQuery();
    }

    public void AddHistory(LeadHistory history)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand("sp_Lead_AddHistory", connection) { CommandType = System.Data.CommandType.StoredProcedure };
        command.Parameters.AddWithValue("@LeadId", history.LeadId);
        command.Parameters.AddWithValue("@OldStatusId", (object?)history.OldStatusId ?? DBNull.Value);
        command.Parameters.AddWithValue("@NewStatusId", history.NewStatusId);
        command.Parameters.AddWithValue("@FollowUpOn", history.FollowUpOn);
        command.Parameters.AddWithValue("@Note", history.Note);
        command.Parameters.AddWithValue("@ChangedByUserId", history.ChangedByUserId);
        command.ExecuteNonQuery();
    }

    public void CreateStatus(string name, int sortOrder, int byUserId)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand("sp_LeadStatus_Create", connection) { CommandType = System.Data.CommandType.StoredProcedure };
        command.Parameters.AddWithValue("@Name", name);
        command.Parameters.AddWithValue("@SortOrder", sortOrder);
        command.Parameters.AddWithValue("@CreatedBy", byUserId);
        command.ExecuteNonQuery();
    }
}
