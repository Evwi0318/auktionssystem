using Dapper;
using MySql.Data.MySqlClient;


public class BidRepository : IBidRepository
{

    private readonly DbConnection _db;

    public BidRepository(DbConnection db)
    {
        _db = db;
    }


    public void Add(Bid bid)
    {
        string sql = "INSERT INTO Bid (UserId, AuctionId, Amount, BidTime) VALUES (@UserId, @AuctionId, @Amount, @BidTime)";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, bid);
    }


    public List<Bid> GetBidsByAuction(int auctionId)
    {
        string sql = "SELECT * FROM Bid WHERE AuctionId = @AuctionId";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Bid>(sql, new { AuctionId = auctionId }).ToList();
    }


    public Bid? GetHighestBid(int auctionId)
    {
        string sql = "SELECT * FROM Bid WHERE AuctionId = @AuctionId " +
                     "ORDER BY Amount DESC LIMIT 1";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Bid>(sql, new { AuctionId = auctionId }).FirstOrDefault();
    }

    public bool UserHasBid(int userId, int auctionId)
    {
        string sql = "SELECT COUNT(*) FROM Bid WHERE UserId = @UserId AND AuctionId = @AuctionId";

        using MySqlConnection connection = _db.GetConnection();

        int count = connection.ExecuteScalar<int>(sql, new { UserId = userId, AuctionId = auctionId });

        return count > 0;
    }




}

