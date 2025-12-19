using System.IO;
using MySql.Data.MySqlClient;

public class DbConnection
{

    private static string GetConnectionString()
    {
        return File.ReadLines("../Auktionen/Database/AuktionenDbConnection.txt").First();
    }

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(GetConnectionString());
    }
}
