using Microsoft.Data.SqlClient;
using TravelERP.Web.ViewModels;

namespace TravelERP.Web.Data.Repositories;

public interface IDashboardRepository
{
    DashboardVm GetAdminMetrics();
    DashboardVm GetAgentMetrics(int userId);
    DashboardVm GetAccountsMetrics();
}

public class DashboardRepository(ISqlConnectionFactory connectionFactory) : IDashboardRepository
{
    public DashboardVm GetAdminMetrics()
    {
        var vm = new DashboardVm();
        using var con = connectionFactory.Create();
        con.Open();
        using var cmd = new SqlCommand("sp_Dashboard_Admin", con) { CommandType = System.Data.CommandType.StoredProcedure };
        using var rd = cmd.ExecuteReader();
        if (rd.Read())
        {
            vm.TotalLeads = rd.GetInt32(rd.GetOrdinal("TotalLeads"));
            vm.LeadsToday = rd.GetInt32(rd.GetOrdinal("LeadsToday"));
            vm.ConvertedLeads = rd.GetInt32(rd.GetOrdinal("ConvertedLeads"));
            vm.TotalRevenue = rd.GetDecimal(rd.GetOrdinal("TotalRevenue"));
            vm.PendingPayments = rd.GetDecimal(rd.GetOrdinal("PendingPayments"));
        }

        if (rd.NextResult())
        {
            while (rd.Read())
            {
                vm.AgentPerformance.Add((rd.GetString(0), rd.GetInt32(1), rd.GetInt32(2)));
            }
        }

        return vm;
    }

    public DashboardVm GetAgentMetrics(int userId)
    {
        var vm = new DashboardVm();
        using var con = connectionFactory.Create();
        con.Open();
        using var cmd = new SqlCommand("sp_Dashboard_Agent", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@UserId", userId);
        using var rd = cmd.ExecuteReader();
        if (rd.Read())
        {
            vm.MyLeads = rd.GetInt32(rd.GetOrdinal("MyLeads"));
            vm.MyFollowUpsToday = rd.GetInt32(rd.GetOrdinal("FollowUpsToday"));
            vm.ConvertedLeads = rd.GetInt32(rd.GetOrdinal("ConvertedLeads"));
        }

        return vm;
    }

    public DashboardVm GetAccountsMetrics()
    {
        var vm = new DashboardVm();
        using var con = connectionFactory.Create();
        con.Open();
        using var cmd = new SqlCommand("sp_Dashboard_Accounts", con) { CommandType = System.Data.CommandType.StoredProcedure };
        using var rd = cmd.ExecuteReader();
        if (rd.Read())
        {
            vm.PendingPayments = rd.GetDecimal(rd.GetOrdinal("PendingPayments"));
            vm.PaidToday = rd.GetDecimal(rd.GetOrdinal("PaidToday"));
            vm.MonthlyRevenue = rd.GetDecimal(rd.GetOrdinal("MonthlyRevenue"));
        }

        return vm;
    }
}
