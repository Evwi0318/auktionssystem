using System.Collections.Generic;
using System.Linq;
using Dapper;
using MySql.Data.MySqlClient;


// Klass som pratar med Auction-tabellen i databasen
public class AuctionRepository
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
}
