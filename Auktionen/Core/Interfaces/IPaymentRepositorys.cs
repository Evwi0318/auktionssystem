
public interface IPaymentRepository
{
    // Skapar en betalning i databasen
    void Create(Payment payment);

    // Hämtar betalningen kopplad till en viss auktion        
    Payment? GetByAuctionId(int auctionId);

    // Hämtar alla betalningar   
    List<Payment> GetAll();
}

