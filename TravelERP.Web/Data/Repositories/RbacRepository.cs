using Microsoft.Data.SqlClient;

namespace TravelERP.Web.Data.Repositories;

public interface IRbacRepository
{
    bool HasPermission(int userId, string permissionCode);
}

public class RbacRepository(ISqlConnectionFactory connectionFactory) : IRbacRepository
{
    public bool HasPermission(int userId, string permissionCode)
    {
        using var connection = connectionFactory.Create();
        connection.Open();
        using var command = new SqlCommand(@"
SELECT COUNT(1)
FROM UserRoles ur
JOIN RolePermissions rp ON rp.RoleId = ur.RoleId
JOIN Permissions p ON p.PermissionId = rp.PermissionId
WHERE ur.UserId=@UserId AND p.PermissionCode=@PermissionCode AND ur.IsActive=1", connection);

        command.Parameters.AddWithValue("@UserId", userId);
        command.Parameters.AddWithValue("@PermissionCode", permissionCode);
        return (int)command.ExecuteScalar()! > 0;
    }
}
