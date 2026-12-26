using MySqlConnector;
namespace Module2.Services;

public class Db(IConfiguration config)
{
    private MySqlCommand Command(MySqlConnection con, string sql, (string, object?)[] args)
    {
        var cmd = new MySqlCommand(sql, con);
        foreach (var (name, value) in args)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        con.Open();
        return cmd;
    }

    public int Execute(string sql, params (string, object?)[] args)
    {
        using var con = new MySqlConnection(config.GetConnectionString("Default"));
        using var cmd = Command(con, sql, args);
        return cmd.ExecuteNonQuery();
    }

    public List<T> Query<T>(string sql, Func<MySqlDataReader, T> map, params (string, object?)[] args)
    {
        using var con = new MySqlConnection(config.GetConnectionString("Default"));
        using var cmd = Command(con, sql, args);
        using var r = cmd.ExecuteReader();
        var list = new List<T>();
        while (r.Read()) list.Add(map(r));
        return list;
    }
}
