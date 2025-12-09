using System.Collections.Generic;
using System.Linq;
using Dapper;
using MySql.Data.MySqlClient;


// Klass som pratar med Auction-tabellen i databasen
public class AuctionRepository : IAuctionRepository
{
    // Håller vår DbConnection
    private readonly DbConnection _dbConnection;

    // Konstruktor vi skickar in en DbConnection när vi skapar klassen
    public AuctionRepository(DbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    // Metod för att hämta alla auktioner från databasen
    public List<Auction> GetAll()
    {
        // SQL-fråga som hämtar alla rader från Auction-tabellen
        string sql = "SELECT * FROM Auction";

        // Öppnar en anslutning till databasen
        using MySqlConnection connection = _dbConnection.GetConnection();

        // Kör SQL-frågan och mappar raderna till Auction-objekt
        List<Auction> auctions = connection.Query<Auction>(sql).ToList();

        // Returnerar listan med auktioner
        return auctions;
    }


    // Metod för att lägga till en ny auktion i databasen
    public void Add(Auction auction)
    {
        // SQL som lägger till en ny rad i Auction-tabellen
        string sql =
            "INSERT INTO Auction (UserId, Title, Description, StartDate, EndDate, MinimumBid, IsClosed) " +
            "VALUES (@UserId, @Title, @Description, @StartDate, @EndDate, @MinimumBid, @IsClosed)";

        // Öppnar anslutning
        using MySqlConnection connection = _dbConnection.GetConnection();

        // Kör SQL och skickar med auction-objektet
        connection.Execute(sql, auction);
    }





}
