using Dapper;
using MySql.Data.MySqlClient;


public class BidRepository : IBidRepository
{

    //Variabel som håller vår Databas koppling
    private readonly DbConnection _db;

    // Konstruktor Tar emot en DbConnection när klassen skapas och sparar den i _db så att alla metoder kan använda den
    public BidRepository(DbConnection db)
    {
        _db = db;
    }


    // Lägger till ett nytt bud
    public void Add(Bid bid)
    {
        string sql = "INSERT INTO Bid (UserId, AuctionId, Amount, BidTime) VALUES (@UserId, @AuctionId, @Amount, @BidTime)";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, bid);
    }


    // Hämtar alla bud för en specifik auktion
    public List<Bid> GetBidsByAuction(int auctionId)
    {
        string sql = "SELECT * FROM Bid WHERE AuctionId = @AuctionId";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Bid>(sql, new { AuctionId = auctionId }).ToList();
    }


    // Hämtar högsta budet för en auktion
    public Bid? GetHighestBid(int auctionId)
    {
        string sql = "SELECT * FROM Bid WHERE AuctionId = @AuctionId " +
                     "ORDER BY Amount DESC LIMIT 1";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Bid>(sql, new { AuctionId = auctionId }).FirstOrDefault();
    }




}

