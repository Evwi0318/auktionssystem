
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


}
