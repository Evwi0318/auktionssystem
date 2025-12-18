using Dapper;
using MySql.Data.MySqlClient;



public class PaymentRepository : IPaymentRepository
{
    //Variabel som håller vår Databas koppling
    private readonly DbConnection _db;

    // Konstruktor Tar emot en DbConnection när klassen skapas och sparar den i _db så att alla metoder kan använda den
    public PaymentRepository(DbConnection db)
    {
        _db = db;
    }

    // Skapar en ny betalning
    public void Create(Payment payment)
    {
        string sql =
            "INSERT INTO Payment (AuctionId, BuyerId, Amount, PaidAt, IsPaid) " +
            "VALUES (@AuctionId, @BuyerId, @Amount, @PaidAt, @IsPaid)";

        using MySqlConnection connection = _db.GetConnection();

        connection.Execute(sql, payment);
    }

    // Hämtar betalningen för en auktion
    public Payment? GetByAuctionId(int auctionId)
    {
        string sql = "SELECT * FROM Payment WHERE AuctionId = @AuctionId";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Payment>(sql, new { AuctionId = auctionId }).FirstOrDefault();
    }

    // Hämtar alla betalningar
    public List<Payment> GetAll()
    {
        string sql = "SELECT * FROM Payment";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Payment>(sql).ToList();
    }

    // Hämtar alla betalningar för en specifik användare
    public List<Payment> GetByUserId(int userId)
    {
        string sql = "SELECT * FROM Payment WHERE BuyerId = @BuyerId ORDER BY PaidAt DESC";

        using MySqlConnection connection = _db.GetConnection();

        return connection.Query<Payment>(sql, new { BuyerId = userId }).ToList();
    }
}
