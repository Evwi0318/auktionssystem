using Dapper;
using MySql.Data.MySqlClient;



public class PaymentRepository : IPaymentRepository
{
    private readonly DbConnection _db;

    public PaymentRepository(DbConnection db)
    {
        _db = db;
    }

    public void Create(Payment payment)
    {
        string sql =
            "INSERT INTO Payment (AuctionId, BuyerId, Amount, PaidAt, IsPaid) " +
            "VALUES (@AuctionId, @BuyerId, @Amount, @PaidAt, @IsPaid)";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, payment);
    }

    public Payment? GetByAuctionId(int auctionId)
    {
        string sql = "SELECT * FROM Payment WHERE AuctionId = @AuctionId";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Payment>(sql, new { AuctionId = auctionId }).FirstOrDefault();
    }

    public List<Payment> GetAll()
    {
        string sql = "SELECT * FROM Payment";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Payment>(sql).ToList();
    }

    public List<Payment> GetByUserId(int userId)
    {
        string sql = "SELECT * FROM Payment WHERE BuyerId = @BuyerId ORDER BY PaidAt DESC";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Payment>(sql, new { BuyerId = userId }).ToList();
    }
}
