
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


}
