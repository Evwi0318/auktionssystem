
public interface IPaymentRepository
{
    void Create(Payment payment);

    Payment? GetByAuctionId(int auctionId);

    List<Payment> GetAll();
    
    List<Payment> GetByUserId(int userId);
}

