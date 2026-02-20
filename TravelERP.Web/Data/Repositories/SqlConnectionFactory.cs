using Microsoft.Data.SqlClient;

namespace TravelERP.Web.Data.Repositories;

public interface ISqlConnectionFactory
{
    SqlConnection Create();
}

public class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    public SqlConnection Create() => new(configuration.GetConnectionString("DefaultConnection"));
}
