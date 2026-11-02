using System.Data;
using Microsoft.Data.SqlClient;

namespace SGH.Web.Data;

public interface IDbConnectionFactory
{
    IDbConnection Create();
}

public class SqlConnectionFactory(IConfiguration config) : IDbConnectionFactory
{
    private readonly string _cs = config.GetConnectionString("Hoteldb")
        ?? throw new InvalidOperationException("Falta ConnectionStrings:Hoteldb");

    public IDbConnection Create() => new SqlConnection(_cs);
}
