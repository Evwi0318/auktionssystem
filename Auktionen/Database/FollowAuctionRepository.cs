
using Dapper;
using MySql.Data.MySqlClient;


public class FollowAuctionRepository : IFollowAuctionRepository
{
    private readonly DbConnection _db;

    public FollowAuctionRepository(DbConnection db)
    {
        _db = db;
    }

    public void Follow(int userId, int auctionId)
    {
        string sql = "INSERT INTO FollowAuction (UserId, AuctionId) VALUES (@UserId, @AuctionId)";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, new { UserId = userId, AuctionId = auctionId });
    }

    public List<FollowAuction> GetFollowedAuctions(int userId)
    {
        string sql = "SELECT * FROM FollowAuction WHERE UserId = @UserId";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<FollowAuction>(sql, new { UserId = userId }).ToList();
    }
}
