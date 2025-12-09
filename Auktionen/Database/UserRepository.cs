using Dapper;
using MySql.Data.MySqlClient;



// Repository som hanterar all databaslogik för User-tabellen
public class UserRepository : IUserRepository
{
    // Håller vår databaskoppling
    private readonly DbConnection _db;

    // skickar in DbConnection i konstruktorn så klassen kan skapa anslutningar
    public UserRepository(DbConnection db)
    {
        _db = db;
    }


}
