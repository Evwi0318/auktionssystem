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


}
