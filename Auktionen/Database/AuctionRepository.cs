using System.Collections.Generic;
using System.Linq;
using Dapper;
using MySql.Data.MySqlClient;


public class AuctionRepository : IAuctionRepository
{
    private readonly DbConnection _dbConnection;

    public AuctionRepository(DbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public List<Auction> GetAll()
    {
        string sql = "SELECT * FROM Auction";

        using MySqlConnection connection = _dbConnection.GetConnection();

        List<Auction> auctions = connection.Query<Auction>(sql).ToList();

        return auctions;
    }


    public void Add(Auction auction)
    {
        string sql =
            "INSERT INTO Auction (UserId, Title, Description, StartDate, EndDate, MinimumBid, IsClosed) " +
            "VALUES (@UserId, @Title, @Description, @StartDate, @EndDate, @MinimumBid, @IsClosed)";

        using MySqlConnection connection = _dbConnection.GetConnection();

        connection.Execute(sql, auction);
    }


    public Auction? GetById(int id)
    {
        string sql = "SELECT * FROM Auction WHERE Id = @Id";

        using MySqlConnection connection = _dbConnection.GetConnection();

        return connection.Query<Auction>(sql, new { Id = id }).FirstOrDefault();
    }


    public List<Auction> GetActiveAuctions()
    {
        string sql = "SELECT * FROM Auction WHERE IsClosed = 0";


        using MySqlConnection connection = _dbConnection.GetConnection();


        return connection.Query<Auction>(sql).ToList();

    }


    public List<Auction> GetByUserId(int userId)
    {
        string sql = "SELECT * FROM Auction WHERE UserId = @UserId";

        using MySqlConnection connection = _dbConnection.GetConnection();

        return connection.Query<Auction>(sql, new { UserId = userId }).ToList();
    }

    public void Update(Auction auction)
    {
        string sql = "UPDATE Auction SET UserId = @UserId, Title = @Title, Description = @Description, " +
                     "StartDate = @StartDate, EndDate = @EndDate, MinimumBid = @MinimumBid, IsClosed = @IsClosed " +
                     "WHERE Id = @Id";

        using MySqlConnection connection = _dbConnection.GetConnection();

        connection.Execute(sql, auction);
    }








}
