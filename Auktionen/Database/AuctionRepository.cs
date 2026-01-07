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


    // Metod för att hämta en specifik auktion via Id
    public Auction? GetById(int id)
    {
        // SQL som hämtar en rad där Id matchar värdet vi skickar in
        string sql = "SELECT * FROM Auction WHERE Id = @Id";

        // Öppnar anslutning
        using MySqlConnection connection = _dbConnection.GetConnection();

        // Kör SQL och returnerar antingen ett Auction-objekt eller null
        return connection.Query<Auction>(sql, new { Id = id }).FirstOrDefault();
    }


    // Metod för att hämta Alla Aktiva Auktinoer (där isclosed = 0)
    public List<Auction> GetActiveAuctions()
    {
        // SQL som hämtar auktioner som inte är stängda
        string sql = "SELECT * FROM Auction WHERE IsClosed = 0";


        // Öppnar anslutning
        using MySqlConnection connection = _dbConnection.GetConnection();


        // Kör SQL och gör om resultatet till en lista med Auction-objekt
        return connection.Query<Auction>(sql).ToList();

    }


    // Hämtar alla auktioner som skapats av en viss användare
    public List<Auction> GetByUserId(int userId)
    {
        string sql = "SELECT * FROM Auction WHERE UserId = @UserId";

        using MySqlConnection connection = _dbConnection.GetConnection();

        return connection.Query<Auction>(sql, new { UserId = userId }).ToList();
    }

    // Uppdaterar en auktion i databasen
    public void Update(Auction auction)
    {
        // SQL-fråga som uppdaterar en auktion baserat på Id
        string sql = "UPDATE Auction SET UserId = @UserId, Title = @Title, Description = @Description, " +
                     "StartDate = @StartDate, EndDate = @EndDate, MinimumBid = @MinimumBid, IsClosed = @IsClosed " +
                     "WHERE Id = @Id";

        // Öppnar anslutning till databasen
        using MySqlConnection connection = _dbConnection.GetConnection();

        // Kör SQL-frågan och skickar med auction-objektet
        connection.Execute(sql, auction);
    }








}
