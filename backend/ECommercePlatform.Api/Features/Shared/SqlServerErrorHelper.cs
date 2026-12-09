using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Shared;

public static class SqlServerErrorHelper
{
    public static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.GetBaseException() is SqlException { Number: 2601 or 2627 };
    }

    public static bool IsForeignKeyViolation(DbUpdateException exception)
    {
        return exception.GetBaseException() is SqlException { Number: 547 };
    }
}
