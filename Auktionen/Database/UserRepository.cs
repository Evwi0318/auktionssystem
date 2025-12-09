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


    // Lägger till en ny användare i databasen
    public void Add(User user)
    {
        string sql =
            "INSERT INTO User (Username, Password, Email, CreatedAt) VALUES (@Username, @Password, @Email, @CreatedAt)";

        using MySqlConnection connection = _db.GetConnection();  // Öppnar anslutningen
        connection.Execute(sql, user);                           // Kör SQL och skickar med user-objektet
    }


    // Hämtar en användare genom Id
    public User? GetById(int id)
    {
        string sql = "SELECT * FROM User WHERE Id = @Id";

        using MySqlConnection connection = _db.GetConnection();
        return connection.Query<User>(sql, new { Id = id }).FirstOrDefault();
        // Returnerar antingen User eller null
    }


    // Hämtar en användare genom användarnamn
    public User? GetByUsername(string username)
    {
        string sql = "SELECT * FROM User WHERE Username = @Username";

        using MySqlConnection connection = _db.GetConnection();
        return connection.Query<User>(sql, new { Username = username }).FirstOrDefault();
    }


    // Hämtar alla användare
    public List<User> GetAll()
    {
        string sql = "SELECT * FROM User";

        using MySqlConnection connection = _db.GetConnection();
        return connection.Query<User>(sql).ToList();   // Gör om till lista
    }


}
