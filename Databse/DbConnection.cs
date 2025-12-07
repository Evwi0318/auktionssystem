using System.IO;                  // För att läsa textfil
using MySql.Data.MySqlClient;     // För MySQL-anslutning

public class DbConnectionFactory
{

    // Läser in databas-anslutningssträngen från textfilen
    private static string GetConnectionString()
    {
        // Läser första raden i filen som innehåller connection string
        return File.ReadLines("AuktionenDbConnection.txt").First();
    }

    // Metod för anslutning till databasen
    // Varje gång vi vill hämta info från databasen så anropar vi denna metod
    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(GetConnectionString());
    }
}
