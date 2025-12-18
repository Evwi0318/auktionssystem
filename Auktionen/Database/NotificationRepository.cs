using Dapper;
using MySql.Data.MySqlClient;

// Repository som hanterar all databaslogik för Notification-tabellen
public class NotificationRepository : INotificationRepository
{
    // Variabel som håller vår databaskoppling
    private readonly DbConnection _db;

    // Konstruktor som tar emot en DbConnection när klassen skapas
    public NotificationRepository(DbConnection db)
    {
        // Sparar databaskopplingen så alla metoder kan använda den
        _db = db;
    }

    // Lägger till en ny notis i databasen
    public void Add(Notification notification)
    {
        // SQL-fråga som lägger till en ny rad i Notification-tabellen
        string sql = "INSERT INTO Notification (UserId, AuctionId, Message, CreatedAt) VALUES (@UserId, @AuctionId, @Message, @CreatedAt)";

        // Öppnar anslutning till databasen
        using MySqlConnection connection = _db.GetConnection();

        // Kör SQL-frågan och skickar med notification-objektet
        connection.Execute(sql, notification);
    }

    // Hämtar alla notiser för en specifik användare
    public List<Notification> GetByUserId(int userId)
    {
        // SQL-fråga som hämtar alla notiser för en användare, sorterade med nyaste först
        string sql = "SELECT * FROM Notification WHERE UserId = @UserId ORDER BY CreatedAt DESC";

        // Öppnar anslutning till databasen
        using MySqlConnection connection = _db.GetConnection();

        // Kör SQL-frågan och returnerar resultatet som en lista
        return connection.Query<Notification>(sql, new { UserId = userId }).ToList();
    }

    // Tar bort en notis baserat på användare och auktion
    public void RemoveByUserAndAuction(int userId, int auctionId)
    {
        // SQL-fråga som tar bort notiser för en specifik användare och auktion
        string sql = "DELETE FROM Notification WHERE UserId = @UserId AND AuctionId = @AuctionId";

        // Öppnar anslutning till databasen
        using MySqlConnection connection = _db.GetConnection();

        // Kör SQL-frågan med userId och auctionId som parametrar
        connection.Execute(sql, new { UserId = userId, AuctionId = auctionId });
    }

    // Räknar antalet notiser för en användare
    public int CountByUserId(int userId)
    {
        // SQL-fråga som räknar antalet notiser för en användare
        string sql = "SELECT COUNT(*) FROM Notification WHERE UserId = @UserId";

        // Öppnar anslutning till databasen
        using MySqlConnection connection = _db.GetConnection();

        // Kör SQL-frågan och returnerar antalet som ett heltal
        return connection.ExecuteScalar<int>(sql, new { UserId = userId });
    }

    // Tar bort alla notiser för stängda auktioner
    public void RemoveNotificationsForClosedAuctions(List<int> closedAuctionIds)
    {
        // Om det inte finns några stängda auktioner, gör ingenting
        if (closedAuctionIds == null || closedAuctionIds.Count == 0)
        {
            return;
        }

        // SQL-fråga som tar bort notiser för stängda auktioner
        string sql = "DELETE FROM Notification WHERE AuctionId IN @AuctionIds";

        // Öppnar anslutning till databasen
        using MySqlConnection connection = _db.GetConnection();

        // Kör SQL-frågan med listan av stängda auktion-ids
        connection.Execute(sql, new { AuctionIds = closedAuctionIds });
    }
}

