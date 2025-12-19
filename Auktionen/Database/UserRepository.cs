using Dapper;
using MySql.Data.MySqlClient;



public class UserRepository : IUserRepository
{
    private readonly DbConnection _db;

    public UserRepository(DbConnection db)
    {
        _db = db;
    }


    public void Add(User user)
    {
        string sql =
            "INSERT INTO User (Username, Password, Email, CreatedAt) VALUES (@Username, @Password, @Email, @CreatedAt)";

        using MySqlConnection connection = _db.GetConnection();
        connection.Execute(sql, user);
    }


    public User? GetById(int id)
    {
        string sql = "SELECT * FROM User WHERE Id = @Id";

        using MySqlConnection connection = _db.GetConnection();
        return connection.Query<User>(sql, new { Id = id }).FirstOrDefault();
    }


    public User? GetByUsername(string username)
    {
        string sql = "SELECT * FROM User WHERE Username = @Username";

        using MySqlConnection connection = _db.GetConnection();
        return connection.Query<User>(sql, new { Username = username }).FirstOrDefault();
    }


    public List<User> GetAll()
    {
        string sql = "SELECT * FROM User";

        using MySqlConnection connection = _db.GetConnection();
        return connection.Query<User>(sql).ToList();
    }


}
