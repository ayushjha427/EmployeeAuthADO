using Microsoft.Data.SqlClient;

public class DbHelper
{
    private readonly string _cs;

    public DbHelper(IConfiguration config)
    {
        _cs = config.GetConnectionString("dbcs");
    }

    public SqlConnection GetConnection()
    {
        return new SqlConnection(_cs);
    }
}
