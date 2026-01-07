
using Dapper;
using MySql.Data.MySqlClient;


// Repository som hanterar FollowAuction-tabellen
public class FollowAuctionRepository : IFollowAuctionRepository
{
    //Variabel som håller vår Databas koppling
    private readonly DbConnection _db;

    // Konstruktor Tar emot en DbConnection när klassen skapas och sparar den i _db så att alla metoder kan använda den
    public FollowAuctionRepository(DbConnection db)
    {
        _db = db;
    }

    // Lägger till en relation där en user följer en auktion
    public void Follow(int userId, int auctionId)
    {
        string sql = "INSERT INTO FollowAuction (UserId, AuctionId) VALUES (@UserId, @AuctionId)";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, new { UserId = userId, AuctionId = auctionId });
    }

    // Hämtar alla auktioner som en viss användare följer
    public List<FollowAuction> GetFollowedAuctions(int userId)
    {
        string sql = "SELECT * FROM FollowAuction WHERE UserId = @UserId";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<FollowAuction>(sql, new { UserId = userId }).ToList();
    }
}
