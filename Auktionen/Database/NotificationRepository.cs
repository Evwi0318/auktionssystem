using Dapper;
using MySql.Data.MySqlClient;

public class NotificationRepository : INotificationRepository
{
    private readonly DbConnection _db;

    public NotificationRepository(DbConnection db)
    {
        _db = db;
    }

    public void Add(Notification notification)
    {
        string sql = "INSERT INTO Notification (UserId, AuctionId, Message, CreatedAt) VALUES (@UserId, @AuctionId, @Message, @CreatedAt)";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, notification);
    }

    public List<Notification> GetByUserId(int userId)
    {
        string sql = "SELECT * FROM Notification WHERE UserId = @UserId ORDER BY CreatedAt DESC";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Notification>(sql, new { UserId = userId }).ToList();
    }

    public void RemoveByUserAndAuction(int userId, int auctionId)
    {
        string sql = "DELETE FROM Notification WHERE UserId = @UserId AND AuctionId = @AuctionId";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, new { UserId = userId, AuctionId = auctionId });
    }

    public int CountByUserId(int userId)
    {
        string sql = "SELECT COUNT(*) FROM Notification WHERE UserId = @UserId";

        using MySqlConnection connection = _db.GetConnection();

        return connection.ExecuteScalar<int>(sql, new { UserId = userId });
    }

    public void RemoveNotificationsForClosedAuctions(List<int> closedAuctionIds)
    {
        if (closedAuctionIds == null || closedAuctionIds.Count == 0)
        {
            return;
        }

        string sql = "DELETE FROM Notification WHERE AuctionId IN @AuctionIds";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, new { AuctionIds = closedAuctionIds });
    }
}

